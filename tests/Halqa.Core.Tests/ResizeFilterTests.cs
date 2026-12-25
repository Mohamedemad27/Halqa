// The resampling filter (#1601) is a preset option: saved by name, Automatic when missing or unknown, so a filter
// from a newer Halqa doesn't make an older one reset the whole presets file.

using System.Text.Json;
using Halqa.Core.Presets;
using Halqa.Core.Settings;

namespace Halqa.Core.Tests;

public class ResizeFilterTests
{
    [Fact]
    public void The_filter_is_saved_by_name_and_read_leniently()
    {
        var preset = new Preset { TargetFormat = "png", Image = { ResizeFilter = ResizeFilter.CatmullRom } };

        var json = JsonSerializer.Serialize(preset, HalqaJsonContext.Default.Preset);

        Assert.Contains("\"resizeFilter\": \"CatmullRom\"", json);
        Assert.Equal(ResizeFilter.CatmullRom, JsonSerializer.Deserialize(json, HalqaJsonContext.Default.Preset)!.Image.ResizeFilter);

        var old = JsonSerializer.Deserialize("""{"targetFormat":"png","image":{"resize":"Percent"}}""", HalqaJsonContext.Default.Preset)!;
        var newer = JsonSerializer.Deserialize("""{"targetFormat":"png","image":{"resize":"Percent","resizeFilter":"Spline36"}}""", HalqaJsonContext.Default.Preset)!;
        Assert.Equal((ResizeMode.Percent, ResizeFilter.Auto), (old.Image.Resize, old.Image.ResizeFilter));
        Assert.Equal((ResizeMode.Percent, ResizeFilter.Auto), (newer.Image.Resize, newer.Image.ResizeFilter));
    }
}
