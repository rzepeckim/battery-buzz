using System.Diagnostics;
using BatteryBuzz.Core.Readers;

namespace BatteryBuzz.Core.Tests;

public class ProcessRunnerTests
{
    private readonly ProcessRunner _runner = new();

    [Fact]
    public async Task Returns_stdout_on_success()
    {
        var output = await _runner.RunAsync("/bin/echo", ["hello world"], TimeSpan.FromSeconds(5));

        Assert.Equal("hello world\n", output);
    }

    [Fact]
    public async Task Arguments_are_not_interpreted_by_a_shell()
    {
        var output = await _runner.RunAsync("/bin/echo", ["$(whoami); `id` \"quoted\""], TimeSpan.FromSeconds(5));

        Assert.Equal("$(whoami); `id` \"quoted\"\n", output);
    }

    [Fact]
    public async Task Returns_null_for_a_missing_executable()
    {
        var output = await _runner.RunAsync("/definitely/not/here", [], TimeSpan.FromSeconds(5));

        Assert.Null(output);
    }

    [Fact]
    public async Task Returns_null_on_non_zero_exit()
    {
        var output = await _runner.RunAsync("/usr/bin/false", [], TimeSpan.FromSeconds(5));

        Assert.Null(output);
    }

    [Fact]
    public async Task Kills_the_process_and_returns_null_on_timeout()
    {
        var watch = Stopwatch.StartNew();

        var output = await _runner.RunAsync("/bin/sleep", ["30"], TimeSpan.FromMilliseconds(300));

        Assert.Null(output);
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(10), $"took {watch.Elapsed}");
    }

    [Fact]
    public async Task Caller_cancellation_propagates()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _runner.RunAsync("/bin/sleep", ["30"], TimeSpan.FromSeconds(30), cts.Token));
    }
}
