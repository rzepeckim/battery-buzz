namespace Loupedeck.BatteryBuzzPlugin
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using BatteryBuzz.Core;
    using BatteryBuzz.Core.Readers;

    // Plugin-level logic: polling timer, alert evaluation, haptics, banner and status.
    // Runs entirely inside the Logi Plugin Service process. No network access.

    public class BatteryBuzzPlugin : Plugin
    {
        private const String AlertStateKey = "alertState";

        // ioreg is cheap and polled often; system_profiler takes seconds and is polled less.
#if DEBUG
        // Debug builds poll fast so the simulator gives feedback within seconds.
        private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);
#else
        private static readonly TimeSpan PollInterval = TimeSpan.FromMinutes(2);
#endif
        private static readonly TimeSpan ProfilerInterval = TimeSpan.FromMinutes(10);

        private readonly SemaphoreSlim _checkGate = new SemaphoreSlim(1, 1);
        private readonly CancellationTokenSource _shutdown = new CancellationTokenSource();

        private BatteryMonitor _monitor;
        private AlertEngine _engine;
        private Notifier _notifier;
        private System.Timers.Timer _timer;
        private DateTime _lastProfilerRead = DateTime.MinValue;

        public override Boolean UsesApplicationApiOnly => true;

        public override Boolean HasNoApplication => true;

        public BatteryBuzzPlugin() => PluginLog.Init(this.Log);

        public override void Load()
        {
            var runner = new ProcessRunner();
            IBatteryReader fast = new CombinedReader(new IoregReader(runner), new MacBatteryReader(runner), new PmsetAccessoryReader(runner));
            IBatteryReader slow = new SystemProfilerReader(runner);
#if DEBUG
            fast = new SimulatorSwitchReader(fast, replacesFastSource: true);
            slow = new SimulatorSwitchReader(slow, replacesFastSource: false);
#endif
            this._monitor = new BatteryMonitor(fast, slow);
            this._notifier = new Notifier(runner);
            this._engine = new AlertEngine(new PluginStateStore(this));

            this.PluginEvents.AddEvent(HapticEvents.SettingSaved, "Setting saved", "Short confirmation that a setting was saved");
            foreach (var waveform in Waveforms.All)
            {
                this.PluginEvents.AddEvent(
                    HapticEvents.ForWaveform(waveform),
                    $"Low battery alert ({waveform})",
                    $"Sent when a device battery drops below the threshold, using the {waveform} pattern");
            }

            this.OnPluginStatusChanged(Loupedeck.PluginStatus.Normal, null);

            this._timer = new System.Timers.Timer(PollInterval.TotalMilliseconds) { AutoReset = true };
            this._timer.Elapsed += (_, _) => _ = this.CheckAsync(manual: false);
            this._timer.Start();

            // First reading right away; the second one follows with the next tick.
            _ = this.CheckAsync(manual: false);
        }

        public override void Unload()
        {
            this._shutdown.Cancel();
            this._timer?.Stop();
            this._timer?.Dispose();
        }

        internal Settings LoadSettings() =>
            Settings.Load(name => this.TryGetPluginSetting(name, out var value) ? value : null);

        internal void SaveThreshold(Int32 threshold) =>
            this.SetPluginSetting(Settings.ThresholdKey, Settings.ParseThreshold(threshold.ToString()).ToString(), false);

        internal void SaveWaveform(String waveform) =>
            this.SetPluginSetting(Settings.WaveformKey, Settings.ParseWaveform(waveform), false);

        internal void SaveBannerEnabled(Boolean enabled) =>
            this.SetPluginSetting(Settings.BannerEnabledKey, enabled ? "true" : "false", false);

        internal void SaveAlertsEnabled(Boolean enabled) =>
            this.SetPluginSetting(Settings.AlertsEnabledKey, enabled ? "true" : "false", false);

        internal void Vibrate(String waveform) =>
            this.RaiseHaptic(HapticEvents.ForWaveform(Settings.ParseWaveform(waveform)));

        internal void ConfirmSettingSaved() => this.RaiseHaptic(HapticEvents.SettingSaved);

        internal void ShowSettingsBanner()
        {
            var settings = this.LoadSettings();
            var text = $"Threshold {settings.Threshold}%, vibration {settings.Waveform}, "
                     + $"banner {(settings.BannerEnabled ? "on" : "off")}, alerts {(settings.AlertsEnabled ? "on" : "off")}";
            _ = this.ShowBannerAsync("Battery Buzz settings", text);
        }

        // Reads all batteries now. Used by the "Check Batteries Now" action.
        internal Task CheckNowAsync() => this.CheckAsync(manual: true);

        // Plays the alert exactly as a real one: a fake device one point below the user's threshold,
        // the selected vibration and, when enabled, the banner. Ignores the mute switch on purpose.
        internal async Task TestAlertAsync()
        {
            var settings = this.LoadSettings();
            var device = NotificationText.TestDevice(settings.Threshold);
            PluginLog.Info($"Test alert at {device.Percent}%, vibration {settings.Waveform}");

            this.Vibrate(settings.Waveform);
            if (settings.BannerEnabled)
            {
                await this.ShowBannerAsync(NotificationText.LowBatteryTitle, NotificationText.LowBattery(new[] { device }))
                    .ConfigureAwait(false);
            }
        }

        private async Task CheckAsync(Boolean manual)
        {
            if (!await this._checkGate.WaitAsync(0).ConfigureAwait(false))
            {
                return; // A check is already running.
            }

            try
            {
                var token = this._shutdown.Token;
                var includeProfiler = manual || DateTime.UtcNow - this._lastProfilerRead >= ProfilerInterval;
                var devices = await this._monitor.ReadAsync(includeProfiler, token).ConfigureAwait(false);
                if (includeProfiler)
                {
                    this._lastProfilerRead = DateTime.UtcNow;
                }

                var settings = this.LoadSettings();

                if (manual)
                {
                    await this.HandleManualCheckAsync(devices, settings).ConfigureAwait(false);
                }
                else
                {
                    await this.HandleScheduledCheckAsync(devices, settings).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException)
            {
                // Plugin is unloading.
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Battery check failed");
            }
            finally
            {
                this._checkGate.Release();
            }
        }

        private async Task HandleScheduledCheckAsync(IReadOnlyList<BatteryDevice> devices, Settings settings)
        {
            var fresh = this._engine.Evaluate(devices, settings.Threshold, settings.AlertsEnabled);
            PluginLog.Verbose($"Check: {devices.Count} device(s) [{String.Join(", ", devices.Select(d => $"{d.Name} {d.Percent}%{(d.Charging ? " charging" : String.Empty)}"))}], threshold {settings.Threshold}%, alerts {(settings.AlertsEnabled ? "on" : "off")}, {fresh.Count} new alert(s)");

            if (fresh.Count > 0)
            {
                PluginLog.Info($"Low battery alert for {fresh.Count} device(s), vibration {settings.Waveform}");
                this.Vibrate(settings.Waveform);

                if (settings.BannerEnabled)
                {
                    await this.ShowBannerAsync(NotificationText.LowBatteryTitle, NotificationText.LowBattery(fresh))
                        .ConfigureAwait(false);
                }
            }

            this.UpdateStatus(settings);
        }

        // An explicit request: always list every device, and buzz only if something is below the threshold.
        private async Task HandleManualCheckAsync(IReadOnlyList<BatteryDevice> devices, Settings settings)
        {
            await this.ShowBannerAsync(NotificationText.OverviewTitle, NotificationText.Overview(devices))
                .ConfigureAwait(false);

            if (settings.AlertsEnabled && devices.Any(d => !d.Charging && d.Percent < settings.Threshold))
            {
                this.Vibrate(settings.Waveform);
            }
        }

        private void UpdateStatus(Settings settings)
        {
            var alerted = this._engine.CurrentlyAlerted;
            if (alerted.Count == 0)
            {
                this.OnPluginStatusChanged(Loupedeck.PluginStatus.Normal, null);
            }
            else
            {
                this.OnPluginStatusChanged(Loupedeck.PluginStatus.Warning, NotificationText.LowBattery(alerted));
            }
        }

        private async Task ShowBannerAsync(String title, String text)
        {
            if (!await this._notifier.ShowAsync(title, text, this._shutdown.Token).ConfigureAwait(false))
            {
                PluginLog.Warning("osascript did not show the banner");
            }
        }

        // Raised from timer threads as well. Whether the SDK accepts that is verified on hardware.
        private void RaiseHaptic(String eventName)
        {
            try
            {
                this.PluginEvents.RaiseEvent(eventName);
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Could not raise haptic event {eventName}");
            }
        }

        private sealed class PluginStateStore : IStateStore
        {
            private readonly BatteryBuzzPlugin _plugin;

            public PluginStateStore(BatteryBuzzPlugin plugin) => this._plugin = plugin;

            public String Load() => this._plugin.TryGetPluginSetting(AlertStateKey, out var value) ? value : null;

            public void Save(String json) => this._plugin.SetPluginSetting(AlertStateKey, json, false);
        }
    }
}
