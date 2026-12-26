namespace Beacon.Core.Tests.Integration;

/// <summary>Bodies meeting the full-height side of a slanted tile that has nothing beside it.</summary>
public class OpenSlantTests : SlantFixture
{
    /// <summary>A flat floor with one slant standing on it, its full-height side in the open.</summary>
    private void LayOpenSlant(TileType type, bool fullSideIsRight)
    {
        Lay(TileType.SlantFloor, 0);
        Map.SetSlant(x: 0, y: GroundRow - 1, type, left: fullSideIsRight ? 0 : 1, right: fullSideIsRight ? 1 : 0);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheOpenFullHeightSideOfASolidSlopeIsAWall(bool fullSideIsRight)
    {
        foreach (var (width, offsetX) in new[] { (12, -6), (20, -10), (25, -8) })
        {
            LayOpenSlant(TileType.SlantFloor, fullSideIsRight);
            var body = Body(width, offsetX, x: fullSideIsRight ? 4 * Tile : -3 * Tile, bottom: GroundRow * Tile);

            void Check() => Assert.Equal(expected: GroundRow * Tile, actual: body.Position.Y);
            Walk(body, velocityX: fullSideIsRight ? -Speed : Speed, steps: 80, Check);

            Assert.True(body.Collision.HitWall);
            Assert.Equal(expected: fullSideIsRight ? Tile : 0, actual: fullSideIsRight ? body.BoxLeft : body.BoxRight);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void WalkingUpASolidSlopeAndOffItsOpenEndLandsBeyondIt(bool fullSideIsRight)
    {
        LayOpenSlant(TileType.SlantFloor, fullSideIsRight);
        var direction = fullSideIsRight ? 1 : -1;
        var body = Body(width: 20, offsetX: -10, x: Tile / 2 - direction * 3 * Tile, bottom: GroundRow * Tile);
        var highest = body.Position.Y;

        void Check()
        {
            highest = Math.Min(highest, body.Position.Y);
            Assert.Equal(expected: direction * Speed, actual: body.Velocity.X);
        }

        Walk(body, velocityX: direction * Speed, steps: 80, Check);

        Assert.Equal(expected: (GroundRow - 1) * Tile, actual: highest);
        Assert.Equal(expected: (GroundRow * Tile, true), actual: (body.Position.Y, body.Collision.IsGrounded));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheOpenFullHeightSideOfASlantedPlatformIsPassable(bool fullSideIsRight)
    {
        LayOpenSlant(TileType.SlantFloorPlatform, fullSideIsRight);
        var direction = fullSideIsRight ? -1 : 1;
        var body = Body(width: 20, offsetX: -10, x: Tile / 2 - direction * 3 * Tile, bottom: GroundRow * Tile);

        void Check()
        {
            Assert.False(body.Collision.HitWall);
            Assert.InRange(actual: body.Position.Y, low: GroundRow * Tile - 1, high: GroundRow * Tile);
        }

        Walk(body, velocityX: direction * Speed, steps: 80, Check);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheOpenFullHeightSideOfASlantedCeilingIsAWall(bool fullSideIsRight)
    {
        Lay(TileType.SlantFloor, 0);
        Map.SetSlant(
            x: 0,
            y: GroundRow - 2,
            TileType.SlantCeiling,
            left: fullSideIsRight ? 1 : 0,
            right: fullSideIsRight ? 0 : 1
        );
        var body = Body(width: 20, offsetX: -10, x: fullSideIsRight ? 4 * Tile : -3 * Tile, bottom: GroundRow * Tile);

        Walk(body, velocityX: fullSideIsRight ? -Speed : Speed, steps: 80, check: () => { });

        Assert.True(body.Collision.HitWall);
        Assert.Equal(expected: fullSideIsRight ? Tile : 0, actual: fullSideIsRight ? body.BoxLeft : body.BoxRight);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void ABodyOnTheTipOfASolidSlopeSeesALedgeOnlyOnTheOpenSide(int direction)
    {
        LayOpenSlant(TileType.SlantFloor, fullSideIsRight: direction > 0);
        var beyond = direction > 0 ? Tile + 2 : -3;
        var body = Body(width: 20, offsetX: -10, x: beyond, bottom: (GroundRow - 1) * Tile);
        Step(body);
        Assert.True(body.Collision.IsGrounded);
        var find = Map.LedgeFinder();

        Assert.True(find.Execute(body, direction, distance: 1));
        Assert.False(find.Execute(body, direction: -direction, distance: 1));
    }
}
