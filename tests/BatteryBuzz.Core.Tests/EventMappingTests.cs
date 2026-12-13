using Xunit;

namespace BatteryBuzz.Core.Tests;

// The plugin raises alert_<waveform> events by name; a missing mapping silently produces no haptics.
public class EventMappingTests
{
    private static string[] MappedEvents()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "BatteryBuzz.slnx")))
        {
            dir = dir.Parent;
        }

        Assert.NotNull(dir);
        var path = Path.Combine(dir!.FullName, "src", "BatteryBuzzPlugin", "package", "events", "extra", "eventMapping.yaml");
        return File.ReadAllLines(path);
    }

    [Fact]
    public void Every_waveform_has_an_alert_event()
    {
        var text = string.Join('\n', MappedEvents());
        foreach (var waveform in Waveforms.All)
        {
            Assert.Contains($"alert_{waveform}", text);
        }
    }

    [Fact]
    public void Setting_saved_event_is_mapped()
    {
        Assert.Contains("setting_saved", string.Join('\n', MappedEvents()));
    }
}
