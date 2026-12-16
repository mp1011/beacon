namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public class DescribeUnsavedTilesTests
{
    [Theory]
    [InlineData(0, "")]
    [InlineData(1, "1 drawn tile is outside every region and will not be saved.")]
    [InlineData(2, "2 drawn tiles are outside every region and will not be saved.")]
    public void CountsThePaintedTilesOutsideEveryRegion(int outside, string expected)
    {
        var state = new EditorState();
        state.Regions.Add(TestEditing.Region(name: "a", x: 0, y: 0));
        state.Painted[new TileCoordinate(X: 1, Y: 1)] = WorldTiles.Empty;
        for (var i = 0; i < outside; i++)
        {
            state.Painted[new TileCoordinate(X: 100 + i, Y: 1)] = WorldTiles.Empty;
        }

        Assert.Equal(expected, actual: new DescribeUnsavedTiles().Execute(state));
    }
}
