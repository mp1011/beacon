namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public class DescribeSaveTests
{
    [Theory]
    [InlineData(2, 0, "Saved: 2 region files written, 0 removed.")]
    [InlineData(1, 3, "Saved: 1 region file written, 3 removed.")]
    public void CountsTheFiles(int written, int removed, string expected) =>
        Assert.Equal(expected, actual: new DescribeSave().Execute(written, removed));
}
