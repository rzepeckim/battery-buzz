using System.Runtime.InteropServices;
using BatteryBuzz.Core.Readers;

namespace BatteryBuzz.Core.Tests;

public class MacBatteryReaderTests
{
    private static string Fixture(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "fixtures", name));

    [Fact]
    public void Apple_silicon_reports_percent_directly()
    {
        var devices = MacBatteryReader.Parse(Fixture("mac-battery-apple-silicon.xml"));

        Assert.Equal([new BatteryDevice("mac:internal-battery", "This Mac", 73, Charging: false)], devices);
    }

    [Fact]
    public void Intel_milliamp_hours_are_converted_to_percent_and_plugged_in_is_detected()
    {
        var devices = MacBatteryReader.Parse(Fixture("mac-battery-intel.xml"));

        // 4120 / 5600 = 73.57 -> 74
        Assert.Equal([new BatteryDevice("mac:internal-battery", "This Mac", 74, Charging: true)], devices);
    }

    [Fact]
    public void Nested_battery_data_does_not_override_top_level_values()
    {
        var devices = MacBatteryReader.Parse(Fixture("mac-battery-unplugged-full.xml"));

        Assert.Equal(100, devices!.Single().Percent);
    }

    [Fact]
    public void Desktop_mac_without_a_battery_is_an_empty_result()
    {
        var devices = MacBatteryReader.Parse(Fixture("mac-battery-none.xml"));

        Assert.NotNull(devices);
        Assert.Empty(devices);
    }

    [Theory]
    [InlineData("<plist><array>")]
    [InlineData("<plist version=\"1.0\"><dict/></plist>")]
    public void Malformed_or_unexpected_output_returns_null(string xml) =>
        Assert.Null(MacBatteryReader.Parse(xml));

    [Fact]
    public void Zero_max_capacity_is_ignored()
    {
        var xml = Fixture("mac-battery-apple-silicon.xml").Replace("<integer>100</integer>", "<integer>0</integer>");

        Assert.Empty(MacBatteryReader.Parse(xml)!);
    }

    [Fact]
    public void Current_above_max_is_clamped_to_100()
    {
        var xml = Fixture("mac-battery-apple-silicon.xml").Replace("<integer>73</integer>", "<integer>130</integer>");

        Assert.Equal(100, MacBatteryReader.Parse(xml)!.Single().Percent);
    }

    [Fact]
    public async Task Failed_command_returns_null() =>
        Assert.Null(await new MacBatteryReader(new FakeRunner(null)).ReadAsync());

    [Fact]
    public async Task Empty_output_is_an_empty_result()
    {
        var result = await new MacBatteryReader(new FakeRunner("")).ReadAsync();

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task Runs_ioreg_with_the_documented_arguments()
    {
        var runner = new FakeRunner("");
        await new MacBatteryReader(runner).ReadAsync();

        Assert.Equal("/usr/sbin/ioreg", runner.LastFile);
        Assert.Equal(["-r", "-a", "-c", "AppleSmartBattery"], runner.LastArguments);
    }

    [Fact]
    public async Task Real_command_returns_a_valid_result_on_this_machine()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return;
        }

        var result = await new MacBatteryReader(new ProcessRunner()).ReadAsync();

        // Null would mean ioreg failed or its output changed shape. Desktops legitimately return empty.
        Assert.NotNull(result);
        Assert.All(result, d => Assert.InRange(d.Percent, 0, 100));
    }
}

public class CombinedReaderTests
{
    [Fact]
    public async Task Concatenates_results_in_order()
    {
        var a = new ScriptedReader(new BatteryDevice[] { new("a", "A", 50) });
        var b = new ScriptedReader(new BatteryDevice[] { new("b", "B", 60) });

        var result = await new CombinedReader(a, b).ReadAsync();

        Assert.Equal(["a", "b"], result!.Select(d => d.Key));
    }

    [Fact]
    public async Task One_failing_reader_fails_the_whole_read()
    {
        var a = new ScriptedReader(new BatteryDevice[] { new("a", "A", 50) });
        var b = new ScriptedReader((IReadOnlyList<BatteryDevice>?)null);

        Assert.Null(await new CombinedReader(a, b).ReadAsync());
    }
}

public class ChargingDeviceTests
{
    private static BatteryDevice Mac(int percent, bool charging) => new("mac", "This Mac", percent, charging);

    [Fact]
    public void Plugged_in_low_device_never_alerts()
    {
        var engine = new AlertEngine();

        for (var i = 0; i < 5; i++)
        {
            Assert.Empty(engine.Evaluate([Mac(5, true)], 20, true));
        }

        Assert.Empty(engine.CurrentlyAlerted);
    }

    [Fact]
    public void Unplugging_while_low_needs_two_fresh_readings()
    {
        var engine = new AlertEngine();
        engine.Evaluate([Mac(10, false)], 20, true);
        engine.Evaluate([Mac(10, true)], 20, true);

        Assert.Empty(engine.Evaluate([Mac(10, false)], 20, true));
        Assert.Single(engine.Evaluate([Mac(10, false)], 20, true));
    }

    [Fact]
    public void Already_alerted_device_stays_alerted_while_plugged_in()
    {
        var engine = new AlertEngine();
        engine.Evaluate([Mac(10, false)], 20, true);
        engine.Evaluate([Mac(10, false)], 20, true);

        engine.Evaluate([Mac(12, true)], 20, true);

        // Charging readings are skipped, so there is no repeat alert after unplugging.
        Assert.Empty(engine.Evaluate([Mac(12, false)], 20, true));
    }
}
