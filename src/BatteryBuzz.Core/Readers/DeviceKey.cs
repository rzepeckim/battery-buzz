namespace BatteryBuzz.Core.Readers;

/// <summary>Normalizes device identities so both data sources agree on them.</summary>
public static class DeviceKey
{
    /// <summary>
    /// Returns an upper-case, colon-separated Bluetooth address (AA:BB:CC:DD:EE:FF) when the input
    /// holds exactly 12 hex digits, otherwise the trimmed input. Null for blank input.
    /// </summary>
    public static string? Normalize(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        var hex = new string(raw.Where(Uri.IsHexDigit).ToArray());
        var onlySeparators = raw.All(c => Uri.IsHexDigit(c) || c is '-' or ':' or ' ');
        if (hex.Length == 12 && onlySeparators)
        {
            hex = hex.ToUpperInvariant();
            return string.Join(':', Enumerable.Range(0, 6).Select(i => hex.Substring(i * 2, 2)));
        }

        return raw.Trim();
    }
}
