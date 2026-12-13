using System.Text.Json;
using System.Text.Json.Serialization;

namespace BatteryBuzz.Core;

public enum AlertState
{
    /// <summary>Waiting for the level to stay under the threshold.</summary>
    Armed,

    /// <summary>Already alerted. Stays quiet until the level recovers.</summary>
    Alerted,
}

/// <summary>Persists the engine state between runs.</summary>
public interface IStateStore
{
    string? Load();

    void Save(string json);
}

/// <summary>
/// Per-device alert state machine. An alert fires only on the transition into the low state, so a
/// device that stays low does not buzz again.
/// <list type="bullet">
/// <item>Armed to Alerted: two consecutive readings below the threshold (ioreg can briefly lie).</item>
/// <item>Alerted to Armed: a reading at or above threshold + 5 points (hysteresis).</item>
/// </list>
/// </summary>
public sealed class AlertEngine
{
    public const int RequiredLowReadings = 2;
    public const int HysteresisPoints = 5;
    public static readonly TimeSpan Retention = TimeSpan.FromDays(30);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly object _lock = new();
    private readonly IStateStore? _store;
    private readonly TimeProvider _time;
    private Snapshot _snapshot;
    private IReadOnlyList<BatteryDevice> _currentlyAlerted = [];

    public AlertEngine(IStateStore? store = null, TimeProvider? time = null)
    {
        _store = store;
        _time = time ?? TimeProvider.System;
        _snapshot = Restore(store);
    }

    /// <summary>Devices from the latest evaluation that are in the Alerted state.</summary>
    public IReadOnlyList<BatteryDevice> CurrentlyAlerted
    {
        get
        {
            lock (_lock)
            {
                return _currentlyAlerted;
            }
        }
    }

    /// <summary>Forgets all device state: everything is Armed and evaluated from scratch.</summary>
    public void Reset()
    {
        lock (_lock)
        {
            ResetStates();
            _currentlyAlerted = [];
            Persist();
        }
    }

    /// <summary>
    /// Feeds one round of readings through the state machine.
    /// </summary>
    /// <returns>
    /// Devices that just entered the Alerted state. Empty while alerts are disabled; state is still
    /// updated then, so enabling alerts later does not replay old ones.
    /// </returns>
    public IReadOnlyList<BatteryDevice> Evaluate(
        IEnumerable<BatteryDevice> readings, int threshold, bool alertsEnabled)
    {
        lock (_lock)
        {
            var now = _time.GetUtcNow();

            if (_snapshot.Threshold != threshold)
            {
                ResetStates();
                _snapshot.Threshold = threshold;
            }

            var fresh = new List<BatteryDevice>();
            var alerted = new List<BatteryDevice>();

            foreach (var device in readings)
            {
                if (!_snapshot.Devices.TryGetValue(device.Key, out var entry))
                {
                    entry = new Entry();
                    _snapshot.Devices[device.Key] = entry;
                }

                entry.LastSeen = now;

                // On external power a low level fixes itself. Do not count it, and do not change state,
                // so unplugging while still low starts a fresh two-reading confirmation.
                if (device.Charging)
                {
                    entry.LowReadings = 0;
                    continue;
                }

                if (Advance(entry, device.Percent, threshold))
                {
                    fresh.Add(device);
                }

                if (entry.State == AlertState.Alerted)
                {
                    alerted.Add(device);
                }
            }

            foreach (var stale in _snapshot.Devices
                         .Where(p => now - p.Value.LastSeen > Retention)
                         .Select(p => p.Key)
                         .ToList())
            {
                _snapshot.Devices.Remove(stale);
            }

            _currentlyAlerted = alerted;
            Persist();

            return alertsEnabled ? fresh : [];
        }
    }

    /// <returns>True when the entry just moved into the Alerted state.</returns>
    private static bool Advance(Entry entry, int percent, int threshold)
    {
        if (entry.State == AlertState.Armed)
        {
            if (percent >= threshold)
            {
                entry.LowReadings = 0;
                return false;
            }

            entry.LowReadings++;
            if (entry.LowReadings < RequiredLowReadings)
            {
                return false;
            }

            entry.State = AlertState.Alerted;
            entry.LowReadings = 0;
            return true;
        }

        if (percent >= threshold + HysteresisPoints)
        {
            entry.State = AlertState.Armed;
            entry.LowReadings = 0;
        }

        return false;
    }

    private void ResetStates()
    {
        foreach (var entry in _snapshot.Devices.Values)
        {
            entry.State = AlertState.Armed;
            entry.LowReadings = 0;
        }
    }

    private void Persist()
    {
        _store?.Save(JsonSerializer.Serialize(_snapshot, JsonOptions));
    }

    private static Snapshot Restore(IStateStore? store)
    {
        var json = store?.Load();
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Snapshot();
        }

        try
        {
            return JsonSerializer.Deserialize<Snapshot>(json, JsonOptions) ?? new Snapshot();
        }
        catch (JsonException)
        {
            return new Snapshot();
        }
    }

    private sealed class Snapshot
    {
        public int? Threshold { get; set; }

        public Dictionary<string, Entry> Devices { get; set; } = new(StringComparer.Ordinal);
    }

    private sealed class Entry
    {
        public AlertState State { get; set; } = AlertState.Armed;

        public int LowReadings { get; set; }

        public DateTimeOffset LastSeen { get; set; }
    }
}
