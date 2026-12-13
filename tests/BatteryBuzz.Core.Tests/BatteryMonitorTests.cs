using BatteryBuzz.Core.Readers;

namespace BatteryBuzz.Core.Tests;

public class BatteryMonitorTests
{
    private static BatteryDevice Dev(string key, string name, int percent) => new(key, name, percent);

    [Fact]
    public void Merge_prefers_ioreg_level_and_profiler_name()
    {
        var merged = BatteryMonitor.Merge(
            [Dev("AA", "Magic Mouse", 17)],
            [Dev("AA", "Michal's Mouse", 25)]);

        Assert.Equal(Dev("AA", "Michal's Mouse", 17), Assert.Single(merged));
    }

    [Fact]
    public void Merge_keeps_devices_seen_by_only_one_source()
    {
        var merged = BatteryMonitor.Merge([Dev("K", "Keyboard", 50)], [Dev("H", "Headphones", 30)]);

        Assert.Equal(["Headphones", "Keyboard"], merged.Select(d => d.Name));
    }

    [Fact]
    public async Task Failed_read_keeps_the_previous_result_of_that_source()
    {
        var fast = new ScriptedReader([Dev("K", "Keyboard", 50)], null);
        var slow = new ScriptedReader([Dev("H", "Headphones", 30)], null);
        var monitor = new BatteryMonitor(fast, slow);

        Assert.Equal(2, (await monitor.ReadAsync(includeProfiler: true)).Count);

        var second = await monitor.ReadAsync(includeProfiler: true);

        Assert.Equal(2, second.Count);
    }

    [Fact]
    public async Task Profiler_is_only_queried_when_requested()
    {
        var fast = new ScriptedReader([Dev("K", "Keyboard", 50)]);
        var slow = new ScriptedReader([Dev("H", "Headphones", 30)]);
        var monitor = new BatteryMonitor(fast, slow);

        await monitor.ReadAsync(includeProfiler: false);

        Assert.Equal(1, fast.Calls);
        Assert.Equal(0, slow.Calls);
    }

    [Fact]
    public async Task A_device_that_disappears_from_a_successful_read_is_dropped()
    {
        var fast = new ScriptedReader([Dev("K", "Keyboard", 50)], []);
        var monitor = new BatteryMonitor(fast, new ScriptedReader());

        await monitor.ReadAsync(false);
        var second = await monitor.ReadAsync(false);

        Assert.Empty(second);
    }
}

/// <summary>Returns the scripted results in order, repeating an empty list once exhausted.</summary>
internal sealed class ScriptedReader : IBatteryReader
{
    private readonly Queue<IReadOnlyList<BatteryDevice>?> _results = new();

    public ScriptedReader(params IReadOnlyList<BatteryDevice>?[] results)
    {
        foreach (var result in results)
        {
            _results.Enqueue(result);
        }
    }

    public int Calls { get; private set; }

    public Task<IReadOnlyList<BatteryDevice>?> ReadAsync(CancellationToken cancellationToken = default)
    {
        Calls++;
        IReadOnlyList<BatteryDevice>? next = _results.Count > 0 ? _results.Dequeue() : Array.Empty<BatteryDevice>();
        return Task.FromResult(next);
    }
}
