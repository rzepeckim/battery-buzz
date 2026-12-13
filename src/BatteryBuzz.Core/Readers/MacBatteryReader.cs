namespace BatteryBuzz.Core.Readers;

/// <summary>
/// Reads the built-in battery of a MacBook from the AppleSmartBattery registry entry. Desktop Macs
/// have no such entry and yield an empty result.
/// </summary>
public sealed class MacBatteryReader(IProcessRunner runner) : IBatteryReader
{
    public const string Executable = "/usr/sbin/ioreg";
    public const string DeviceKey = "mac:internal-battery";
    public const string DeviceName = "This Mac";
    private static readonly string[] Arguments = ["-r", "-a", "-c", "AppleSmartBattery"];

    public async Task<IReadOnlyList<BatteryDevice>?> ReadAsync(CancellationToken cancellationToken = default)
    {
        var output = await runner.RunAsync(Executable, Arguments, ProcessRunner.DefaultTimeout, cancellationToken)
            .ConfigureAwait(false);

        if (output is null)
        {
            return null;
        }

        return string.IsNullOrWhiteSpace(output) ? [] : Parse(output);
    }

    public static IReadOnlyList<BatteryDevice>? Parse(string plistXml)
    {
        object? root;
        try
        {
            root = PlistParser.Parse(plistXml);
        }
        catch (System.Xml.XmlException)
        {
            return null;
        }

        if (root is not List<object?> entries)
        {
            return null;
        }

        // Only top-level keys are read: the nested BatteryData dictionary repeats some names with
        // other units.
        foreach (var entry in entries)
        {
            if (entry is Dictionary<string, object?> dict && TryReadBattery(dict, out var device))
            {
                return [device];
            }
        }

        return [];
    }

    private static bool TryReadBattery(Dictionary<string, object?> dict, out BatteryDevice device)
    {
        device = null!;

        if (!dict.TryGetValue("BatteryInstalled", out var installed) || installed is not true)
        {
            return false;
        }

        // Apple Silicon reports percent with MaxCapacity 100. Intel reports mAh for both values, so
        // the ratio is correct for either.
        if (!dict.TryGetValue("CurrentCapacity", out var current) || current is not long currentValue
            || !dict.TryGetValue("MaxCapacity", out var max) || max is not long maxValue
            || currentValue < 0 || maxValue <= 0)
        {
            return false;
        }

        var percent = (int)Math.Min(100, Math.Round(100.0 * currentValue / maxValue, MidpointRounding.AwayFromZero));
        var pluggedIn = dict.TryGetValue("ExternalConnected", out var external) && external is true;

        device = new BatteryDevice(DeviceKey, DeviceName, percent, pluggedIn);
        return true;
    }
}

/// <summary>
/// Runs several readers as one source. Fails as a whole when any of them fails, so the monitor keeps
/// the previous complete result instead of silently dropping that reader's devices.
/// </summary>
public sealed class CombinedReader(params IBatteryReader[] readers) : IBatteryReader
{
    public async Task<IReadOnlyList<BatteryDevice>?> ReadAsync(CancellationToken cancellationToken = default)
    {
        var all = new List<BatteryDevice>();
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var reader in readers)
        {
            var result = await reader.ReadAsync(cancellationToken).ConfigureAwait(false);
            if (result is null)
            {
                return null;
            }

            // A later reader may list a device an earlier one already reported.
            all.AddRange(result.Where(d => names.Add(DeviceNames.Normalize(d.Name))));
        }

        return all;
    }
}
