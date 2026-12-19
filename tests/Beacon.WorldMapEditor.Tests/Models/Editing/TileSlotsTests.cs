namespace Beacon.WorldMapEditor.Tests.Models.Editing;

public class TileSlotsTests
{
    private static readonly List<string> Catalog = ["tiles", "rock", "temple"];

    [Fact]
    public void TranslatesCatalogSlotsToTheRegionsOwnOrderAndBack()
    {
        var rock = TileId.Pack(slot: 1, cell: 4);
        var temple = TileId.Pack(slot: 2, cell: 7);

        var (sheets, toFile) = TileSlots.ForFile(
            regionSets: ["temple", "tiles"],
            Catalog,
            numbers: [rock, temple, 9, 0]
        );

        Assert.Equal(expected: ["temple", "tiles", "rock"], actual: sheets);
        Assert.Equal(expected: TileId.Pack(slot: 0, cell: 7), actual: toFile(temple));
        Assert.Equal(expected: TileId.Pack(slot: 1, cell: 9), actual: toFile(9));
        Assert.Equal(expected: TileId.Pack(slot: 2, cell: 4), actual: toFile(rock));
        Assert.Equal(expected: 0, actual: toFile(0));
        foreach (var number in new[] { rock, temple, 9 })
        {
            var back = TileSlots.ToCatalog(Catalog, fileSheets: sheets, number: toFile(number));
            Assert.Equal(expected: number, actual: back);
        }
    }
}
