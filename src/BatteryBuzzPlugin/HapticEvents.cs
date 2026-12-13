namespace Loupedeck.BatteryBuzzPlugin
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using BatteryBuzz.Core;

    // Event names are matched by the SDK against package/events/extra/eventMapping.yaml.
    // They are case sensitive, so every name is built here and nowhere else.
    internal static class HapticEvents
    {
        public const String AlertPrefix = "alert_";

        // Short confirmation after a setting was saved. Mapped to the "completed" waveform.
        public const String SettingSaved = "setting_saved";

        // One event per waveform, because the mapping from event to waveform is fixed in YAML.
        public static IReadOnlyList<String> AlertEvents { get; } =
            Waveforms.All.Select(HapticEvents.ForWaveform).ToList();

        public static String ForWaveform(String waveform) => HapticEvents.AlertPrefix + waveform;
    }
}
