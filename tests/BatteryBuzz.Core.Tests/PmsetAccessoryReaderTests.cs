using System.Runtime.InteropServices;
using BatteryBuzz.Core.Readers;

namespace BatteryBuzz.Core.Tests;

public class PmsetAccessoryReaderTests
{
    private static string Fixture() =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "fixtures", "pmset-accps-sample.txt"));

    [Fact]
    public void Parses_accessories_from_the_fixture()
    {
        var devices = PmsetAccessoryReader.Parse(Fixture())!.ToDictionary(d => d.Name);

        Assert.Equal(3, devices.Count);
        Assert.Equal(70, devices["MX Master 4"].Percent);
        Assert.False(devices["MX Master 4"].Charging);
        Assert.Equal(12, devices["Sample Keyboard"].Percent);
        Assert.Equal("accessory:MX Master 4", devices["MX Master 4"].Key);
    }

    [Fact]
    public void Internal_battery_and_case_entries_are_skipped()
    {
        var devices = PmsetAccessoryReader.Parse(Fixture())!;

        Assert.DoesNotContain(devices, d => d.Name.StartsWith("InternalBattery", StringComparison.Ordinal));
        Assert.DoesNotContain(devices, d => d.Name.EndsWith("Case", StringComparison.Ordinal));
    }

    [Fact]
    public void Charging_state_is_detected_and_discharging_is_not()
    {
        var devices = PmsetAccessoryReader.Parse(Fixture())!.ToDictionary(d => d.Name);

        Assert.True(devices["Miczi’s AirPods Pro"].Charging);
        Assert.False(devices["Sample Keyboard"].Charging);
    }

    [Fact]
    public void Macroman_apostrophe_replacement_character_is_restored() =>
        Assert.Contains(PmsetAccessoryReader.Parse(Fixture())!, d => d.Name == "Miczi’s AirPods Pro");

    [Fact]
    public void A_name_that_looks_like_a_level_cannot_change_the_level()
    {
        var text = "Now drawing from 'Battery Power'\n -Fake (id=1)\t99%; x (id=2)\t5%; y (id=3)\t40%; discharging\n";

        var device = Assert.Single(PmsetAccessoryReader.Parse(text)!);

        Assert.Equal(99, device.Percent);
    }

    [Fact]
    public void Out_of_range_levels_are_ignored()
    {
        var text = "Now drawing from 'Battery Power'\n -Broken (id=1)\t150%; discharging\n";

        Assert.Empty(PmsetAccessoryReader.Parse(text)!);
    }

    [Fact]
    public void Header_only_output_is_an_empty_result() =>
        Assert.Empty(PmsetAccessoryReader.Parse("Now drawing from 'AC Power'\n")!);

    [Theory]
    [InlineData("")]
    [InlineData("something else entirely")]
    public void Unexpected_output_returns_null(string text) =>
        Assert.Null(PmsetAccessoryReader.Parse(text));

    [Fact]
    public async Task Failed_command_returns_null() =>
        Assert.Null(await new PmsetAccessoryReader(new FakeRunner(null)).ReadAsync());

    [Fact]
    public async Task Runs_pmset_with_the_documented_arguments()
    {
        var runner = new FakeRunner("Now drawing from 'AC Power'\n");
        await new PmsetAccessoryReader(runner).ReadAsync();

        Assert.Equal("/usr/bin/pmset", runner.LastFile);
        Assert.Equal(["-g", "accps"], runner.LastArguments);
    }

    [Fact]
    public async Task Real_command_returns_a_valid_result_on_this_machine()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return;
        }

        var result = await new PmsetAccessoryReader(new ProcessRunner()).ReadAsync();

        Assert.NotNull(result);
        Assert.All(result, d => Assert.InRange(d.Percent, 0, 100));
    }
}

public class DuplicateDeviceTests
{
    [Fact]
    public void Profiler_entry_is_dropped_when_a_fast_source_has_the_same_name()
    {
        var fast = new[] { new BatteryDevice("accessory:Miczi’s AirPods Pro", "Miczi’s AirPods Pro", 100) };
        var slow = new[] { new BatteryDevice("AA:BB", "Miczi's AirPods Pro", 90) };

        var merged = BatteryMonitor.Merge(fast, slow);

        Assert.Equal(100, Assert.Single(merged).Percent);
    }

    [Fact]
    public async Task Combined_reader_lists_a_device_only_once()
    {
        var a = new ScriptedReader(new BatteryDevice[] { new("a", "Magic Mouse", 50) });
        var b = new ScriptedReader(new BatteryDevice[] { new("b", "magic mouse", 49), new("c", "Other", 10) });

        var result = await new CombinedReader(a, b).ReadAsync();

        Assert.Equal(["a", "c"], result!.Select(d => d.Key));
    }
}
