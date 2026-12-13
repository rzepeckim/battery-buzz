namespace BatteryBuzz.Core.Readers;

/// <summary>Source of battery readings. Null means the source failed, not that it found nothing.</summary>
public interface IBatteryReader
{
    Task<IReadOnlyList<BatteryDevice>?> ReadAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Reads mice, keyboards and trackpads: HID services in the IO registry that expose BatteryPercent.
/// </summary>
public sealed class IoregReader(IProcessRunner runner) : IBatteryReader
{
    public const string Executable = "/usr/sbin/ioreg";
    private static readonly string[] Arguments = ["-r", "-a", "-k", "BatteryPercent"];

    public async Task<IReadOnlyList<BatteryDevice>?> ReadAsync(CancellationToken cancellationToken = default)
    {
        var output = await runner.RunAsync(Executable, Arguments, ProcessRunner.DefaultTimeout, cancellationToken)
            .ConfigureAwait(false);

        // ioreg prints nothing when no registry entry matches, which is a valid empty result.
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

        if (root is null)
        {
            return null;
        }

        var found = new Dictionary<string, BatteryDevice>(StringComparer.Ordinal);
        Walk(root, found);
        return found.Values.ToList();
    }

    private static void Walk(object? node, Dictionary<string, BatteryDevice> found)
    {
        switch (node)
        {
            case List<object?> list:
                foreach (var item in list)
                {
                    Walk(item, found);
                }

                break;

            case Dictionary<string, object?> dict:
                if (TryReadDevice(dict, out var device))
                {
                    // The same device can appear as several registry entries; keep the lowest level.
                    if (!found.TryGetValue(device.Key, out var existing) || device.Percent < existing.Percent)
                    {
                        found[device.Key] = device;
                    }
                }

                foreach (var value in dict.Values)
                {
                    if (value is List<object?> or Dictionary<string, object?>)
                    {
                        Walk(value, found);
                    }
                }

                break;
        }
    }

    private static bool TryReadDevice(Dictionary<string, object?> dict, out BatteryDevice device)
    {
        device = null!;

        if (!dict.TryGetValue("BatteryPercent", out var raw) || raw is not long percent || percent is < 0 or > 100)
        {
            return false;
        }

        var product = GetString(dict, "Product");
        var key = DeviceKey.Normalize(GetString(dict, "DeviceAddress")) ?? product;
        if (key is null)
        {
            return false;
        }

        device = new BatteryDevice(key, product ?? key, (int)percent);
        return true;
    }

    private static string? GetString(Dictionary<string, object?> dict, string name) =>
        dict.TryGetValue(name, out var value) && value is string s && !string.IsNullOrWhiteSpace(s)
            ? s.Trim()
            : null;
}
