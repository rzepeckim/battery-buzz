#if DEBUG
namespace Loupedeck.BatteryBuzzPlugin
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text.Json;
    using System.Threading;
    using System.Threading.Tasks;

    using BatteryBuzz.Core;
    using BatteryBuzz.Core.Readers;

    // Debug builds only: replaces ioreg and system_profiler with a JSON file written by a local
    // simulator, so alerts can be tested without draining a real battery. Never compiled into Release.
    internal sealed class SimulatedBatteryReader : IBatteryReader
    {
        public static readonly String FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".battery-buzz-sim", "devices.json");

        public static Boolean IsActive => File.Exists(FilePath);

        public Task<IReadOnlyList<BatteryDevice>> ReadAsync(CancellationToken cancellationToken = default)
        {
            var result = new List<BatteryDevice>();
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(FilePath));
                foreach (var item in doc.RootElement.EnumerateArray())
                {
                    var name = item.GetProperty("name").GetString();
                    var percent = item.GetProperty("percent").GetInt32();
                    if (!String.IsNullOrEmpty(name) && percent >= 0 && percent <= 100)
                    {
                        result.Add(new BatteryDevice("sim:" + name, name, percent));
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is JsonException || ex is InvalidOperationException)
            {
                PluginLog.Warning("Simulator file unreadable: " + ex.Message);
            }

            return Task.FromResult<IReadOnlyList<BatteryDevice>>(result);
        }
    }

    // Uses the simulator file while it exists, otherwise the real reader. The simulator file replaces
    // the fast source; the slow source then reports nothing so real devices do not mix in.
    internal sealed class SimulatorSwitchReader : IBatteryReader
    {
        private readonly IBatteryReader _real;
        private readonly Boolean _replacesFastSource;
        private readonly SimulatedBatteryReader _sim = new SimulatedBatteryReader();

        public SimulatorSwitchReader(IBatteryReader real, Boolean replacesFastSource)
        {
            this._real = real;
            this._replacesFastSource = replacesFastSource;
        }

        public Task<IReadOnlyList<BatteryDevice>> ReadAsync(CancellationToken cancellationToken = default)
        {
            if (!SimulatedBatteryReader.IsActive)
            {
                return this._real.ReadAsync(cancellationToken);
            }

            return this._replacesFastSource
                ? this._sim.ReadAsync(cancellationToken)
                : Task.FromResult<IReadOnlyList<BatteryDevice>>(new List<BatteryDevice>());
        }
    }
}
#endif
