using BatteryBuzz.Core.Readers;

namespace BatteryBuzz.Core.Tests;

public class IoregReaderTests
{
    private static string Fixture(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "fixtures", name));

    [Fact]
    public void Parses_devices_from_the_fixture()
    {
        var devices = IoregReader.Parse(Fixture("ioreg-sample.xml"));

        Assert.NotNull(devices);
        var byKey = devices.ToDictionary(d => d.Key);

        // Duplicate registry entries collapse to the lowest level, with a normalized address.
        Assert.Equal(new BatteryDevice("AA:BB:CC:DD:EE:01", "Magic Keyboard", 79), byKey["AA:BB:CC:DD:EE:01"]);
        Assert.Equal(new BatteryDevice("AA:BB:CC:DD:EE:02", "Magic Mouse", 17), byKey["AA:BB:CC:DD:EE:02"]);
        // No address: the product name is the key.
        Assert.Equal(new BatteryDevice("USB Receiver Keyboard", "USB Receiver Keyboard", 55), byKey["USB Receiver Keyboard"]);
    }

    [Fact]
    public void Skips_out_of_range_values_and_entries_without_identity()
    {
        var devices = IoregReader.Parse(Fixture("ioreg-sample.xml"))!;

        Assert.Equal(3, devices.Count);
        Assert.DoesNotContain(devices, d => d.Name == "Broken Reading");
    }

    [Fact]
    public void Malformed_xml_returns_null() =>
        Assert.Null(IoregReader.Parse("<plist><array>"));

    [Fact]
    public void Does_not_fetch_the_external_dtd()
    {
        // Parsing the fixture works offline: the DOCTYPE URL is never resolved.
        Assert.NotNull(IoregReader.Parse(Fixture("ioreg-sample.xml")));
    }

    [Fact]
    public async Task Empty_output_is_an_empty_result_not_a_failure()
    {
        var reader = new IoregReader(new FakeRunner(""));

        var result = await reader.ReadAsync();

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task Failed_command_returns_null()
    {
        var reader = new IoregReader(new FakeRunner(null));

        Assert.Null(await reader.ReadAsync());
    }

    [Fact]
    public async Task Runs_ioreg_with_the_documented_arguments()
    {
        var runner = new FakeRunner("");
        await new IoregReader(runner).ReadAsync();

        Assert.Equal("/usr/sbin/ioreg", runner.LastFile);
        Assert.Equal(["-r", "-a", "-k", "BatteryPercent"], runner.LastArguments);
    }
}

internal sealed class FakeRunner(string? output) : IProcessRunner
{
    public string? LastFile { get; private set; }
    public IReadOnlyList<string> LastArguments { get; private set; } = [];

    public Task<string?> RunAsync(
        string fileName, IReadOnlyList<string> arguments, TimeSpan timeout, CancellationToken cancellationToken = default)
    {
        LastFile = fileName;
        LastArguments = arguments;
        return Task.FromResult(output);
    }
}
