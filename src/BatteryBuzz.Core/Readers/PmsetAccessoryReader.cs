using System.Text.RegularExpressions;

namespace BatteryBuzz.Core.Readers;

/// <summary>
/// Reads Bluetooth accessories from <c>pmset -g accps</c>, the same source macOS uses for the
/// battery percentage next to a device in the Bluetooth menu. This covers devices that expose no
/// battery in ioreg or system_profiler, such as Logitech mice over Bluetooth LE.
/// </summary>
/// <remarks>
/// pmset has no plist output for accessories (<c>-xml</c> lists only the internal battery), so the
/// text is parsed. The pattern is anchored on the fixed tail of each line, <c>(id=N)</c>, a tab and
/// the percentage, so a device name cannot change what is read as the level.
/// </remarks>
public sealed partial class PmsetAccessoryReader(IProcessRunner runner) : IBatteryReader
{
    public const string Executable = "/usr/bin/pmset";
    public const string KeyPrefix = "accessory:";
    private const string HeaderPrefix = "Now drawing from";
    private static readonly string[] Arguments = ["-g", "accps"];

    [GeneratedRegex(@"^\s*-(?<name>.+?) \(id=\d+\)\t(?<percent>\d{1,3})%;(?<rest>.*)$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LinePattern();

    public async Task<IReadOnlyList<BatteryDevice>?> ReadAsync(CancellationToken cancellationToken = default)
    {
        var output = await runner.RunAsync(Executable, Arguments, ProcessRunner.DefaultTimeout, cancellationToken)
            .ConfigureAwait(false);

        return output is null ? null : Parse(output);
    }

    public static IReadOnlyList<BatteryDevice>? Parse(string text)
    {
        var lines = text.Split('\n');
        if (!lines[0].StartsWith(HeaderPrefix, StringComparison.Ordinal))
        {
            return null;
        }

        var devices = new List<BatteryDevice>();
        foreach (var line in lines.Skip(1))
        {
            var match = LinePattern().Match(line.TrimEnd('\r'));
            if (!match.Success)
            {
                continue;
            }

            // macOS prints this tool's text in MacRoman, so a typographic apostrophe arrives as an
            // invalid UTF-8 byte.
            var name = match.Groups["name"].Value.Replace('�', '’').Trim();
            var percent = int.Parse(match.Groups["percent"].Value, System.Globalization.CultureInfo.InvariantCulture);

            // The internal battery has its own reader. The AirPods case is a second entry for the
            // same product and would alert on its own.
            if (percent > 100 || name.StartsWith("InternalBattery", StringComparison.Ordinal)
                || name.EndsWith(" Case", StringComparison.Ordinal))
            {
                continue;
            }

            var charging = match.Groups["rest"].Value
                .Split(';', StringSplitOptions.TrimEntries)
                .Contains("charging", StringComparer.Ordinal);

            devices.Add(new BatteryDevice(KeyPrefix + name, name, percent, charging));
        }

        return devices;
    }
}
