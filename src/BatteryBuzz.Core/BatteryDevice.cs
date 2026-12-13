namespace BatteryBuzz.Core;

/// <summary>A device with a known battery level.</summary>
/// <param name="Key">Stable identity: the Bluetooth address, or the product name when there is none.</param>
/// <param name="Name">Name shown to the user.</param>
/// <param name="Percent">Battery level, 0-100.</param>
/// <param name="Charging">The device is on external power. Such a device is listed but never alerts.</param>
public sealed record BatteryDevice(string Key, string Name, int Percent, bool Charging = false);

public static class DeviceNames
{
    /// <summary>Name reduced to letters and digits, so the same device written with different
    /// apostrophes or encodings compares equal.</summary>
    public static string Normalize(string name) =>
        new(name.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
}
