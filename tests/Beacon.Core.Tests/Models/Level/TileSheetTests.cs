namespace Beacon.Core.Tests.Models.Level;

public class TileSheetTests
{
    private static readonly TileSheet Sheet = new TileMap().WithSheet().Sheets[TileSheet.DefaultName];

    [Theory]
    [InlineData(1, 0, 0)]
    [InlineData(8, 112, 0)]
    [InlineData(9, 0, 16)]
    [InlineData(64, 112, 112)]
    public void TheSourceRegionIsTheIdsCellCountedRowMajorFromTheTopLeft(int id, int x, int y) =>
        Assert.Equal(expected: new PixelRect(X: x, Y: y, Width: 16, Height: 16), actual: Sheet.SourceRegion(id));
}
