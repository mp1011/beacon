namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class DescribeBrokenSlantsTests
{
    private static string Describe(params TileCoordinate[] tiles) => new DescribeBrokenSlants().Execute(tiles);

    [Fact]
    public void NamesATileAndCountsSeveral()
    {
        var first = new TileCoordinate(X: 3, Y: -4);

        Assert.Equal(expected: "", actual: Describe());
        Assert.Contains(expectedSubstring: "(3, -4)", actualString: Describe(first));
        Assert.StartsWith(expectedStartString: "2 ", actualString: Describe(first, new TileCoordinate(X: 9, Y: 9)));
    }
}
