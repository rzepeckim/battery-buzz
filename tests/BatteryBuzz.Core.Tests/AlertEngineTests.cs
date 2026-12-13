namespace BatteryBuzz.Core.Tests;

public class AlertEngineTests
{
    private const int Threshold = 20;

    private static BatteryDevice Dev(int percent, string key = "A") => new(key, $"Device {key}", percent);

    private static IReadOnlyList<BatteryDevice> Eval(
        AlertEngine engine, int percent, string key = "A", int threshold = Threshold, bool enabled = true) =>
        engine.Evaluate([Dev(percent, key)], threshold, enabled);

    [Fact]
    public void A_single_low_reading_does_not_alert()
    {
        var engine = new AlertEngine();

        Assert.Empty(Eval(engine, 10));
    }

    [Fact]
    public void Two_consecutive_low_readings_alert_once()
    {
        var engine = new AlertEngine();

        Assert.Empty(Eval(engine, 19));
        Assert.Single(Eval(engine, 18));
        Assert.Empty(Eval(engine, 17));
        Assert.Empty(Eval(engine, 5));
    }

    [Fact]
    public void A_recovered_reading_between_lows_resets_the_streak()
    {
        var engine = new AlertEngine();

        Assert.Empty(Eval(engine, 15));
        Assert.Empty(Eval(engine, 40));
        Assert.Empty(Eval(engine, 15));
        Assert.Single(Eval(engine, 14));
    }

    [Fact]
    public void Reading_equal_to_threshold_is_not_low()
    {
        var engine = new AlertEngine();

        Assert.Empty(Eval(engine, 20));
        Assert.Empty(Eval(engine, 20));
    }

    [Fact]
    public void Hysteresis_prevents_a_series_of_alerts_around_the_threshold()
    {
        var engine = new AlertEngine();
        Eval(engine, 19);
        Assert.Single(Eval(engine, 19));

        // 19-24 never re-arms, so no further alerts.
        foreach (var level in new[] { 21, 19, 24, 19, 21, 18 })
        {
            Assert.Empty(Eval(engine, level));
        }
    }

    [Fact]
    public void Rearms_from_threshold_plus_five_and_can_alert_again()
    {
        var engine = new AlertEngine();
        Eval(engine, 19);
        Eval(engine, 19);

        Assert.Empty(Eval(engine, 25));
        Assert.Empty(Eval(engine, 15));
        Assert.Single(Eval(engine, 14));
    }

    [Fact]
    public void Muted_alerts_still_update_state_and_leave_no_backlog()
    {
        var engine = new AlertEngine();

        Assert.Empty(Eval(engine, 10, enabled: false));
        Assert.Empty(Eval(engine, 10, enabled: false));

        // Alerts are switched back on while the device is still low: it was already alerted.
        Assert.Empty(Eval(engine, 10, enabled: true));
        Assert.Empty(Eval(engine, 10, enabled: true));
    }

    [Fact]
    public void Muted_recovery_is_tracked()
    {
        var engine = new AlertEngine();
        Eval(engine, 10, enabled: false);
        Eval(engine, 10, enabled: false);
        Eval(engine, 80, enabled: false);

        Assert.Empty(Eval(engine, 10));
        Assert.Single(Eval(engine, 10));
    }

    [Fact]
    public void Changing_the_threshold_rearms_everything()
    {
        var engine = new AlertEngine();
        Eval(engine, 15);
        Assert.Single(Eval(engine, 15));

        // Same level, new threshold: evaluated from scratch, so two more readings are needed.
        Assert.Empty(Eval(engine, 15, threshold: 30));
        Assert.Single(Eval(engine, 15, threshold: 30));
    }

    [Fact]
    public void Several_devices_alert_together_and_independently()
    {
        var engine = new AlertEngine();
        var round = new[] { Dev(12, "A"), Dev(18, "B"), Dev(90, "C") };

        Assert.Empty(engine.Evaluate(round, Threshold, true));
        var alerts = engine.Evaluate(round, Threshold, true);

        Assert.Equal(["A", "B"], alerts.Select(d => d.Key).Order());
        Assert.Equal(["A", "B"], engine.CurrentlyAlerted.Select(d => d.Key).Order());
    }

    [Fact]
    public void CurrentlyAlerted_empties_when_everything_is_charged()
    {
        var engine = new AlertEngine();
        Eval(engine, 10);
        Eval(engine, 10);
        Assert.Single(engine.CurrentlyAlerted);

        Eval(engine, 90);

        Assert.Empty(engine.CurrentlyAlerted);
    }

    [Fact]
    public void State_survives_a_restart_so_the_same_discharge_does_not_alert_twice()
    {
        var store = new MemoryStore();
        var first = new AlertEngine(store);
        Eval(first, 10);
        Assert.Single(Eval(first, 10));

        var restarted = new AlertEngine(store);

        Assert.Empty(Eval(restarted, 9));
        Assert.Empty(Eval(restarted, 9));
    }

    [Fact]
    public void A_disconnected_device_keeps_its_state()
    {
        var store = new MemoryStore();
        var engine = new AlertEngine(store);
        Eval(engine, 10);
        Eval(engine, 10);

        engine.Evaluate([], Threshold, true); // device gone for a while

        var reconnected = new AlertEngine(store);
        Assert.Empty(Eval(reconnected, 10));
        Assert.Empty(Eval(reconnected, 10));
    }

    [Fact]
    public void Entries_unseen_for_thirty_days_are_dropped()
    {
        var time = new FakeTime();
        var store = new MemoryStore();
        var engine = new AlertEngine(store, time);
        Eval(engine, 10);
        Eval(engine, 10);

        time.Advance(TimeSpan.FromDays(31));
        engine.Evaluate([Dev(90, "other")], Threshold, true); // prunes "A"

        // "A" starts over: it needs two low readings again.
        Assert.Empty(Eval(engine, 10));
        Assert.Single(Eval(engine, 10));
    }

    [Fact]
    public void Corrupt_stored_state_is_ignored()
    {
        var engine = new AlertEngine(new MemoryStore("{not json"));

        Assert.Empty(Eval(engine, 10));
        Assert.Single(Eval(engine, 10));
    }

    [Fact]
    public void Reset_rearms_all_devices()
    {
        var engine = new AlertEngine();
        Eval(engine, 10);
        Eval(engine, 10);

        engine.Reset();

        Assert.Empty(Eval(engine, 10));
        Assert.Single(Eval(engine, 10));
    }
}

internal sealed class MemoryStore(string? initial = null) : IStateStore
{
    public string? Json { get; private set; } = initial;

    public string? Load() => Json;

    public void Save(string json) => Json = json;
}

internal sealed class FakeTime : TimeProvider
{
    private DateTimeOffset _now = new(2026, 12, 13, 12, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => _now;

    public void Advance(TimeSpan by) => _now += by;
}
