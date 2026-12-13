namespace Loupedeck.BatteryBuzzPlugin
{
    using System;

    using BatteryBuzz.Core;

    // Action Editor command that holds the global settings. Values are stored per assignment by
    // Options+, so every change is also copied into the plugin settings the engine reads.
    public class AlertSettingsCommand : ActionEditorCommand
    {
        private const String ThresholdControl = "threshold";
        private const String WaveformControl = "waveform";
        private const String BannerControl = "bannerEnabled";
        private const String TestButton = "testVibration";

        public AlertSettingsCommand()
        {
            this.Name = "BatteryAlertSettings";
            this.DisplayName = "Battery Alert Settings";
            this.GroupName = "Battery Buzz";
            this.Description = "Low battery threshold, vibration pattern and banner. Press to show current settings.";

            this.ActionEditor.AddControlEx(
                new ActionEditorSlider(ThresholdControl, "Threshold", "Alert when a battery drops below this level")
                    .SetValues(Settings.MinThreshold, Settings.MaxThreshold, Settings.DefaultThreshold, Settings.ThresholdStep)
                    .SetFormatString("{0}%"));
            this.ActionEditor.AddControlEx(new ActionEditorListbox(WaveformControl, "Vibration"));
            this.ActionEditor.AddControlEx(new ActionEditorCheckbox(BannerControl, "Show banner").SetDefaultValue(true));
            this.ActionEditor.AddControlEx(new ActionEditorButton(TestButton, "Test vibration"));

            this.ActionEditor.ListboxItemsRequested += this.OnListboxItemsRequested;
            this.ActionEditor.ControlValueChanged += this.OnControlValueChanged;
        }

        // Pressing the assigned button saves what is configured and shows it.
        protected override Boolean RunCommand(ActionEditorActionParameters actionParameters)
        {
            var plugin = (BatteryBuzzPlugin)this.Plugin;

            if (actionParameters.TryGetInt32(ThresholdControl, out var threshold))
            {
                plugin.SaveThreshold(threshold);
            }

            if (actionParameters.TryGetString(WaveformControl, out var waveform))
            {
                plugin.SaveWaveform(waveform);
            }

            if (actionParameters.TryGetBoolean(BannerControl, out var banner))
            {
                plugin.SaveBannerEnabled(banner);
            }

            plugin.ShowSettingsBanner();
            return true;
        }

        private void OnListboxItemsRequested(Object sender, ActionEditorListboxItemsRequestedEventArgs e)
        {
            if (!e.ControlName.EqualsNoCase(WaveformControl))
            {
                return;
            }

            foreach (var waveform in Waveforms.All)
            {
                e.AddItem(waveform, Humanize(waveform), null);
            }

            e.SetSelectedItemName(((BatteryBuzzPlugin)this.Plugin).LoadSettings().Waveform);
        }

        private void OnControlValueChanged(Object sender, ActionEditorControlValueChangedEventArgs e)
        {
            var plugin = (BatteryBuzzPlugin)this.Plugin;

            if (e.ControlName.EqualsNoCase(ThresholdControl))
            {
                if (Int32.TryParse(e.ActionEditorState.GetControlValue(ThresholdControl), out var threshold))
                {
                    plugin.SaveThreshold(threshold);
                }
            }
            else if (e.ControlName.EqualsNoCase(WaveformControl))
            {
                plugin.SaveWaveform(e.ActionEditorState.GetControlValue(WaveformControl));
                plugin.Vibrate(plugin.LoadSettings().Waveform);
            }
            else if (e.ControlName.EqualsNoCase(BannerControl))
            {
                plugin.SaveBannerEnabled(Settings.ParseBool(e.ActionEditorState.GetControlValue(BannerControl), true));
            }
            else if (e.ControlName.EqualsNoCase(TestButton))
            {
                plugin.Vibrate(Settings.ParseWaveform(e.ActionEditorState.GetControlValue(WaveformControl)));
            }
        }

        private static String Humanize(String waveform)
        {
            var text = waveform.Replace('_', ' ');
            return Char.ToUpperInvariant(text[0]) + text.Substring(1);
        }
    }
}
