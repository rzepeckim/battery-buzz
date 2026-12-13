using System.Globalization;
using System.Text.Json;

namespace BatteryBuzz.Core.Readers;

/// <summary>
/// Reads connected Bluetooth devices, including headphones, from
/// <c>system_profiler -json SPBluetoothDataType</c>. The command takes a few seconds.
/// </summary>
public sealed class SystemProfilerReader(IProcessRunner runner) : IBatteryReader
{
    public const string Executable = "/usr/sbin/system_profiler";
    private static readonly string[] Arguments = ["-json", "SPBluetoothDataType"];

    // Left and right earbuds are compared; the charging case is ignored on purpose.
    private static readonly string[] EarbudKeys = ["device_batteryLevelLeft", "device_batteryLevelRight"];
    private const string MainKey = "device_batteryLevelMain";

    public async Task<IReadOnlyList<BatteryDevice>?> ReadAsync(CancellationToken cancellationToken = default)
    {
        var output = await runner.RunAsync(Executable, Arguments, ProcessRunner.DefaultTimeout, cancellationToken)
            .ConfigureAwait(false);

        return output is null ? null : Parse(output);
    }

    public static IReadOnlyList<BatteryDevice>? Parse(string json)
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(json);
        }
        catch (JsonException)
        {
            return null;
        }

        using (document)
        {
            if (!document.RootElement.TryGetProperty("SPBluetoothDataType", out var controllers)
                || controllers.ValueKind != JsonValueKind.Array)
            {
                return null;
            }

            var devices = new List<BatteryDevice>();
            foreach (var controller in controllers.EnumerateArray())
            {
                if (controller.ValueKind != JsonValueKind.Object
                    || !controller.TryGetProperty("device_connected", out var connected)
                    || connected.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                // Each entry is an object with a single property: the device name.
                foreach (var entry in connected.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.Object))
                {
                    foreach (var named in entry.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Object))
                    {
                        if (TryReadDevice(named.Name, named.Value, out var device))
                        {
                            devices.Add(device);
                        }
                    }
                }
            }

            return devices;
        }
    }

    private static bool TryReadDevice(string name, JsonElement properties, out BatteryDevice device)
    {
        device = null!;

        var earbuds = EarbudKeys
            .Select(k => ReadPercent(properties, k))
            .Where(p => p is not null)
            .Select(p => p!.Value)
            .ToList();

        int? percent = earbuds.Count > 0 ? earbuds.Min() : ReadPercent(properties, MainKey);
        if (percent is null)
        {
            return false; // No battery data for this device.
        }

        var address = properties.TryGetProperty("device_address", out var a) && a.ValueKind == JsonValueKind.String
            ? DeviceKey.Normalize(a.GetString())
            : null;

        device = new BatteryDevice(address ?? name, name, percent.Value);
        return true;
    }

    private static int? ReadPercent(JsonElement properties, string key)
    {
        if (!properties.TryGetProperty(key, out var value))
        {
            return null;
        }

        var text = value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Number => value.GetRawText(),
            _ => null,
        };

        text = text?.Trim().TrimEnd('%').Trim();
        return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var percent)
               && percent is >= 0 and <= 100
            ? percent
            : null;
    }
}
