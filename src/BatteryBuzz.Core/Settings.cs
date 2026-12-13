using System.Globalization;

namespace BatteryBuzz.Core;

/// <summary>The 15 haptic waveforms available in the Logi Actions SDK.</summary>
public static class Waveforms
{
    public const string Default = "knock";

    public static readonly IReadOnlyList<string> All =
    [
        "sharp_state_change", "damp_state_change", "sharp_collision", "damp_collision",
        "subtle_collision", "happy_alert", "angry_alert", "completed", "square", "wave",
        "firework", "mad", "knock", "jingle", "ringing",
    ];

    public static bool IsValid(string? name) => name is not null && All.Contains(name);
}

/// <summary>User settings with validation. Invalid or missing values fall back to defaults.</summary>
public sealed record Settings(int Threshold, string Waveform, bool BannerEnabled, bool AlertsEnabled)
{
    public const string ThresholdKey = "threshold";
    public const string WaveformKey = "waveform";
    public const string BannerEnabledKey = "bannerEnabled";
    public const string AlertsEnabledKey = "alertsEnabled";

    public const int DefaultThreshold = 20;
    public const int MinThreshold = 5;
    public const int MaxThreshold = 50;
    public const int ThresholdStep = 5;

    public static Settings Defaults { get; } = new(DefaultThreshold, Waveforms.Default, true, true);

    /// <summary>Builds settings from a key lookup such as the plugin settings store.</summary>
    public static Settings Load(Func<string, string?> get) => new(
        ParseThreshold(get(ThresholdKey)),
        ParseWaveform(get(WaveformKey)),
        ParseBool(get(BannerEnabledKey), true),
        ParseBool(get(AlertsEnabledKey), true));

    public static int ParseThreshold(string? raw) =>
        int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
        && value is >= MinThreshold and <= MaxThreshold
            ? value
            : DefaultThreshold;

    public static string ParseWaveform(string? raw) => Waveforms.IsValid(raw) ? raw! : Waveforms.Default;

    public static bool ParseBool(string? raw, bool fallback) =>
        bool.TryParse(raw, out var value) ? value : fallback;
}
