namespace BatteryBuzz.Core.Tests;

public class NotifierTests
{
    private static BatteryDevice Dev(string name, int percent) => new(name, name, percent);

    [Fact]
    public void Single_device_text()
    {
        Assert.Equal(
            "AirPods Pro: 12%",
            NotificationText.LowBattery([Dev("AirPods Pro", 12)]));
    }

    [Fact]
    public void Several_devices_are_listed_on_one_line()
    {
        Assert.Equal(
            "AirPods 12%, Magic Keyboard 18%",
            NotificationText.LowBattery([Dev("AirPods", 12), Dev("Magic Keyboard", 18)]));
    }

    [Fact]
    public void Overview_lists_all_devices_and_handles_none()
    {
        Assert.Equal("A 80%, B 12%", NotificationText.Overview([Dev("A", 80), Dev("B", 12)]));
        Assert.Contains("No Bluetooth", NotificationText.Overview([]));
    }

    [Fact]
    public void Sanitize_removes_control_characters()
    {
        Assert.Equal("a b c", NotificationText.Sanitize("a\nb\u0007\tc"));
    }

    [Fact]
    public void Sanitize_truncates_to_200_characters()
    {
        var text = NotificationText.Sanitize(new string('x', 500));

        Assert.Equal(200, text.Length);
        Assert.EndsWith("…", text);
    }

    [Fact]
    public void Sanitize_does_not_split_surrogate_pairs()
    {
        var text = NotificationText.Sanitize(new string('x', 198) + "\U0001F600\U0001F600");

        Assert.True(text.Length <= 200);
        Assert.False(char.IsHighSurrogate(text[^2]));
    }

    [Fact]
    public async Task Hostile_device_names_cannot_change_the_script()
    {
        var runner = new FakeRunner("");
        var hostile = "\" & (do shell script \"touch /tmp/pwned\") & \"";

        var shown = await new Notifier(runner)
            .ShowAsync(NotificationText.LowBatteryTitle, NotificationText.LowBattery([Dev(hostile, 5)]));

        Assert.True(shown);
        Assert.Equal("/usr/bin/osascript", runner.LastFile);

        // Script lines are exactly the constant script; the hostile text is only a trailing argument.
        var args = runner.LastArguments;
        Assert.Equal(
            ["-e", "on run argv", "-e", "display notification (item 2 of argv) with title (item 1 of argv)", "-e", "end run"],
            args.Take(6));
        Assert.Equal(8, args.Count);
        Assert.Equal("Low battery", args[6]);
        Assert.Contains("do shell script", args[7]);
        Assert.DoesNotContain(args.Take(6), a => a.Contains("do shell script"));
    }

    [Fact]
    public async Task Failed_osascript_reports_false()
    {
        var shown = await new Notifier(new FakeRunner(null)).ShowAsync("t", "x");

        Assert.False(shown);
    }
}

public class TestAlertTextTests
{
    [Theory]
    [InlineData(20, 19)]
    [InlineData(5, 4)]
    [InlineData(50, 49)]
    [InlineData(0, 0)]
    public void Test_device_is_one_point_below_the_threshold(int threshold, int expected) =>
        Assert.Equal(expected, NotificationText.TestDevice(threshold).Percent);

    [Fact]
    public void Test_alert_text_matches_a_real_alert()
    {
        var text = NotificationText.LowBattery([NotificationText.TestDevice(25)]);

        Assert.Equal("Test device: 24%", text);
    }

    [Fact]
    public void Test_device_would_trigger_the_engine()
    {
        var engine = new AlertEngine();
        var device = NotificationText.TestDevice(20);

        engine.Evaluate([device], 20, true);

        Assert.Single(engine.Evaluate([device], 20, true));
    }
}
