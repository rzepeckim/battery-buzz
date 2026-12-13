using BatteryBuzz.Core.Readers;

namespace BatteryBuzz.Core.Tests;

public class SystemProfilerReaderTests
{
    private static string Fixture() =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "fixtures", "system_profiler-sample.json"));

    [Fact]
    public void Earbuds_use_the_lowest_of_left_and_right_and_ignore_the_case()
    {
        var devices = SystemProfilerReader.Parse(Fixture())!;

        var buds = Assert.Single(devices, d => d.Name == "Test AirPods Pro");
        Assert.Equal(12, buds.Percent);
        Assert.Equal("14:14:7D:00:00:01", buds.Key);
    }

    [Fact]
    public void Single_battery_devices_use_the_main_level()
    {
        var devices = SystemProfilerReader.Parse(Fixture())!;

        Assert.Contains(new BatteryDevice("AA:BB:CC:DD:EE:02", "Test Magic Mouse", 64), devices);
    }

    [Fact]
    public void A_single_reporting_earbud_is_enough()
    {
        var devices = SystemProfilerReader.Parse(Fixture())!;

        Assert.Equal(45, Assert.Single(devices, d => d.Name == "Left Bud Only").Percent);
    }

    [Fact]
    public void Devices_without_battery_data_and_case_only_devices_are_skipped()
    {
        var devices = SystemProfilerReader.Parse(Fixture())!;

        Assert.DoesNotContain(devices, d => d.Name == "Test Speaker");
        Assert.DoesNotContain(devices, d => d.Name == "Case Only Buds");
    }

    [Fact]
    public void Disconnected_devices_are_ignored()
    {
        var devices = SystemProfilerReader.Parse(Fixture())!;

        Assert.DoesNotContain(devices, d => d.Name == "Test Phone");
        Assert.Equal(3, devices.Count);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{}")]
    [InlineData("{\"SPBluetoothDataType\": 5}")]
    public void Unexpected_output_returns_null(string json) =>
        Assert.Null(SystemProfilerReader.Parse(json));

    [Fact]
    public void Controller_without_connected_devices_gives_an_empty_list()
    {
        var devices = SystemProfilerReader.Parse("{\"SPBluetoothDataType\":[{\"device_not_connected\":[]}]}");

        Assert.NotNull(devices);
        Assert.Empty(devices);
    }

    [Fact]
    public async Task Runs_system_profiler_with_the_documented_arguments()
    {
        var runner = new FakeRunner("{\"SPBluetoothDataType\":[]}");

        var result = await new SystemProfilerReader(runner).ReadAsync();

        Assert.NotNull(result);
        Assert.Equal("/usr/sbin/system_profiler", runner.LastFile);
        Assert.Equal(["-json", "SPBluetoothDataType"], runner.LastArguments);
    }
}
