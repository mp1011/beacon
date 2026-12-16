namespace Beacon.Core.Tests.Commands.Movement;

public class PushOutOfTilesTests
{
    // The tile at (2, 2) spans 32..48 on both axes.
    private const int Tile = 2 * TileMap.TileSize;
    private const int TileEnd = 3 * TileMap.TileSize;

    private readonly TileMap _map = TestTileMaps.Open();

    private static Orc Actor(int width = 12, int height = 24, bool facingLeft = false)
    {
        var orc = new Orc { FacingLeft = facingLeft };
        orc.Sprite.Wear(TestSpriteSheets.Boxed(width, height));
        return orc;
    }

    private void PushOut(Orc orc) =>
        new PushOutOfTiles(new FindSolidTiles(_map.TypeFinder())).Execute(body: orc, orc.FacingLeft);

    [Fact]
    public void AFrameGrownIntoACeilingMovesTheActorDownByTheOverlap()
    {
        _map.SetSolid(x: 2, y: 2);
        var orc = Actor();
        orc.BoxLeft = 34;
        orc.BoxTop = TileEnd;
        orc.Sprite.Wear(TestSpriteSheets.Boxed(width: 12, height: 26));

        PushOut(orc);

        Assert.Equal(expected: (34, TileEnd), actual: (orc.BoxLeft, orc.BoxTop));
    }

    // A wall tile up and to the left, which the box's top-left corner reaches into.
    [Theory]
    [InlineData(3, 5)]
    [InlineData(2, 2)]
    public void TheSmallestClearingMoveIsTakenAndSidewaysWinsATie(int intoSide, int intoCeiling)
    {
        _map.SetSolid(x: 2, y: 2);
        var orc = Actor();
        orc.BoxLeft = TileEnd - intoSide;
        orc.BoxTop = TileEnd - intoCeiling;

        PushOut(orc);

        Assert.Equal(expected: (TileEnd, TileEnd - intoCeiling), actual: (orc.BoxLeft, orc.BoxTop));
    }

    // 14 px to clear the tile either way, and 15 px downward.
    [Theory]
    [InlineData(false, Tile - 12)]
    [InlineData(true, TileEnd)]
    public void WithEqualRoomBothWaysItMovesAwayFromWhereItFaces(bool facingLeft, int expectedLeft)
    {
        _map.SetSolid(x: 2, y: 2);
        var orc = Actor(facingLeft: facingLeft);
        orc.BoxLeft = Tile + 2;
        orc.BoxTop = TileEnd - 15;

        PushOut(orc);

        Assert.Equal(expected: (expectedLeft, TileEnd - 15), actual: (orc.BoxLeft, orc.BoxTop));
    }

    [Fact]
    public void AnActorOverlappingNothingIsNotMoved()
    {
        _map.SetSolid(x: 2, y: 2);
        var orc = Actor();
        orc.BoxLeft = TileEnd;
        orc.BoxTop = Tile;
        orc.Subpixel.X = 40;

        PushOut(orc);

        Assert.Equal(expected: (TileEnd, Tile, (sbyte)40), actual: (orc.BoxLeft, orc.BoxTop, orc.Subpixel.X));
    }

    [Fact]
    public void WithNoClearSpotWithinATileTheActorIsNotMoved()
    {
        for (var x = -3; x <= 7; x++)
        {
            _map.SetSolid(x, y: 2);
            _map.SetSolid(x, y: 4);
        }

        var orc = Actor(height: TileMap.TileSize + 4);
        orc.BoxLeft = Tile;
        orc.BoxTop = TileEnd - 4;

        PushOut(orc);

        Assert.Equal(expected: (Tile, TileEnd - 4), actual: (orc.BoxLeft, orc.BoxTop));
    }
}
