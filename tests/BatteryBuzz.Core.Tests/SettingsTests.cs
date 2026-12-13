using BatteryBuzz.Core;

namespace BatteryBuzz.Core.Tests;

public class SettingsTests
{
    [Theory]
    [InlineData("5", 5)]
    [InlineData("20", 20)]
    [InlineData("50", 50)]
    [InlineData("4", 20)]
    [InlineData("51", 20)]
    [InlineData("abc", 20)]
    [InlineData("", 20)]
    [InlineData(null, 20)]
    [InlineData("12.5", 20)]
    public void Threshold_is_validated(string? raw, int expected) =>
        Assert.Equal(expected, Settings.ParseThreshold(raw));

    [Fact]
    public void Waveform_falls_back_to_knock_when_unknown()
    {
        Assert.Equal("ringing", Settings.ParseWaveform("ringing"));
        Assert.Equal("knock", Settings.ParseWaveform("Ringing"));
        Assert.Equal("knock", Settings.ParseWaveform("nope"));
        Assert.Equal("knock", Settings.ParseWaveform(null));
    }

    [Theory]
    [InlineData("true", false, true)]
    [InlineData("False", true, false)]
    [InlineData("yes", true, true)]
    [InlineData(null, false, false)]
    public void Bool_falls_back_when_invalid(string? raw, bool fallback, bool expected) =>
        Assert.Equal(expected, Settings.ParseBool(raw, fallback));

    [Fact]
    public void Load_with_nothing_stored_gives_defaults() =>
        Assert.Equal(Settings.Defaults, Settings.Load(_ => null));

    [Fact]
    public void Load_reads_all_keys()
    {
        var store = new Dictionary<string, string>
        {
            [Settings.ThresholdKey] = "35",
            [Settings.WaveformKey] = "wave",
            [Settings.BannerEnabledKey] = "false",
            [Settings.AlertsEnabledKey] = "false",
        };

        var settings = Settings.Load(k => store.GetValueOrDefault(k));

        Assert.Equal(new Settings(35, "wave", false, false), settings);
    }

    [Fact]
    public void There_are_fifteen_distinct_waveforms() =>
        Assert.Equal(15, Waveforms.All.Distinct().Count());
}
