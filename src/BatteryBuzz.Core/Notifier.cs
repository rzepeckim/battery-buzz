using System.Text;
using BatteryBuzz.Core.Readers;

namespace BatteryBuzz.Core;

/// <summary>Builds the banner texts. Device names are user-controlled, so everything is sanitized.</summary>
public static class NotificationText
{
    public const int MaxLength = 200;
    public const string LowBatteryTitle = "Low battery";
    public const string OverviewTitle = "Battery levels";
    public const string TestDeviceName = "Test device";

    /// <summary>A made-up device one point under the threshold, used to preview a real alert.</summary>
    public static BatteryDevice TestDevice(int threshold) =>
        new("test", TestDeviceName, Math.Clamp(threshold - 1, 0, 100));

    /// <summary>Removes control characters and truncates to <see cref="MaxLength"/> characters.</summary>
    public static string Sanitize(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            if (c is '\r' or '\n' or '\t')
            {
                builder.Append(' ');
            }
            else if (!char.IsControl(c))
            {
                builder.Append(c);
            }
        }

        var clean = builder.ToString().Trim();
        if (clean.Length <= MaxLength)
        {
            return clean;
        }

        var cut = MaxLength - 1;
        if (char.IsHighSurrogate(clean[cut - 1]))
        {
            cut--; // do not split a surrogate pair
        }

        return clean[..cut] + "…";
    }

    /// <summary>One device: "AirPods Pro: 12%". Several: "AirPods 12%, Keyboard 18%".</summary>
    public static string LowBattery(IReadOnlyList<BatteryDevice> devices)
    {
        if (devices.Count == 1)
        {
            var only = devices[0];
            return Sanitize($"{Sanitize(only.Name)}: {only.Percent}%");
        }

        return Sanitize(List(devices));
    }

    /// <summary>Banner for "check now": every known device and its level.</summary>
    public static string Overview(IReadOnlyList<BatteryDevice> devices) =>
        devices.Count == 0
            ? "No Bluetooth devices with battery data found"
            : Sanitize(List(devices));

    private static string List(IReadOnlyList<BatteryDevice> devices) =>
        string.Join(", ", devices.Select(d => $"{Sanitize(d.Name)} {d.Percent}%"));
}

/// <summary>Shows a macOS banner through <c>osascript</c>.</summary>
public sealed class Notifier(IProcessRunner runner)
{
    public const string Executable = "/usr/bin/osascript";

    // The script is constant. Title and text are passed as argv items, never spliced into the
    // script, so a device name containing quotes cannot inject AppleScript.
    internal static readonly string[] ScriptLines =
    [
        "on run argv",
        "display notification (item 2 of argv) with title (item 1 of argv)",
        "end run",
    ];

    public async Task<bool> ShowAsync(string title, string text, CancellationToken cancellationToken = default)
    {
        var arguments = new List<string>();
        foreach (var line in ScriptLines)
        {
            arguments.Add("-e");
            arguments.Add(line);
        }

        arguments.Add(NotificationText.Sanitize(title));
        arguments.Add(NotificationText.Sanitize(text));

        var result = await runner.RunAsync(Executable, arguments, ProcessRunner.DefaultTimeout, cancellationToken)
            .ConfigureAwait(false);
        return result is not null;
    }
}
