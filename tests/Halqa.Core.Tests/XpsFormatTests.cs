// XPS and OpenXPS (#613), read by Halqa and never written: general office formats, shown with every field off.

using Halqa.Core.Formats;

namespace Halqa.Core.Tests;

public class XpsFormatTests
{
    [Theory]
    [InlineData("invoice.xps", "xps")]
    [InlineData("SCAN.OXPS", "oxps")]
    public void Xps_files_are_detected_as_read_only_general_documents(string file, string id)
    {
        var format = FormatRegistry.Detect(file);

        Assert.Same(FormatRegistry.Get(id), format);
        Assert.Equal(FormatCategory.Document, format!.Category);
        Assert.False(format.Writable);
        Assert.Equal(FormatGrade.General, FormatFields.GradeOf(format));
        Assert.True(FormatFields.IsShown(id, new HashSet<string>(FormatFields.All.Select(f => f.Id))));
    }
}
