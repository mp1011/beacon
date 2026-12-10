namespace Beacon.Core.Tests.Commands.Movement;

public class SeparateBodiesTests
{
    private const int FloorRow = 10;
    private const int FloorTop = FloorRow * TileMap.TileSize;

    private readonly TileMap _map = TestTileMaps.Open();

    /// <summary>12x24.</summary>
    private readonly Player _small = new();

    /// <summary>20x38.</summary>
    private readonly Orc _large = new();

    public SeparateBodiesTests()
    {
        for (var x = 0; x < 20; x++)
        {
            _map.SetSolid(x, FloorRow);
        }
    }

    [Fact]
    public void LeavesBodiesThatDoNotOverlapAlone()
    {
        Stand(_small, 40);
        Stand(_large, 60);

        Separate(Box(_small), Box(_large));

        Assert.Equal(40, _small.BoxLeft);
        Assert.Equal(60, _large.BoxLeft);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void AMovingSmallBodyIsSlowedByTheLargeOnesShareOfTheWidth(int direction)
    {
        Stand(_small, direction > 0 ? 48 : 80);
        Stand(_large, 60);
        var smallBefore = Box(_small);
        var largeBefore = Box(_large);
        var start = Total(_small);
        var largeStart = Total(_large);
        _small.AddSubpixels(direction * 320, 0);

        Separate(smallBefore, largeBefore);

        // 320 subpixels shared by widths 12 and 20: both move 120, so the boxes stay flush.
        Assert.Equal(start + direction * 120, Total(_small));
        Assert.Equal(largeStart + direction * 120, Total(_large));
        AssertNoOverlap();
    }

    [Fact]
    public void AMovingLargeBodyKeepsMoreOfItsSpeed()
    {
        Stand(_small, 48);
        Stand(_large, 60);
        var smallBefore = Box(_small);
        var largeBefore = Box(_large);
        var start = Total(_large);
        _large.AddSubpixels(-320, 0);

        Separate(smallBefore, largeBefore);

        Assert.Equal(start - 200, Total(_large));
        AssertNoOverlap();
    }

    [Fact]
    public void KeepsTheHorizontalVelocity()
    {
        Stand(_small, 48);
        Stand(_large, 60);
        var smallBefore = Box(_small);
        _small.Velocity.X = 383;
        _small.AddSubpixels(383, 0);

        Separate(smallBefore, Box(_large));

        Assert.Equal(383, _small.Velocity.X);
        Assert.Equal(0, _large.Velocity.X);
    }

    [Fact]
    public void ABodyAgainstAWallCannotBePushedIntoIt()
    {
        _map.SetSolid(5, FloorRow - 1); // Left edge at x = 80.
        Stand(_large, 60);
        Stand(_small, 48);
        var smallBefore = Box(_small);
        var largeBefore = Box(_large);
        _small.AddSubpixels(383, 0);

        Separate(smallBefore, largeBefore);

        Assert.Equal(60, _large.BoxLeft);
        Assert.Equal(48, _small.BoxLeft);
        AssertNoOverlap();
    }

    [Fact]
    public void LandingOnAGroundedBodyStandsOnIt()
    {
        Stand(_large, 60);
        _large.Collision.IsGrounded = true;
        _small.BoxLeft = 64;
        _small.BoxTop = _large.BoxTop - _small.Height - 1;
        var smallBefore = Box(_small);
        _small.Velocity.Y = 765;
        _small.AddSubpixels(0, 765);

        Separate(smallBefore, Box(_large));

        Assert.Equal(_large.BoxTop, _small.BoxBottom);
        Assert.Equal(FloorTop, _large.BoxBottom);
        Assert.Equal(0, _small.Velocity.Y);
        Assert.Equal(0, _small.Subpixel.Y);
        Assert.True(_small.Collision.IsGrounded);
    }

    [Fact]
    public void RestingOnAGroundedBodyCountsAsGrounded()
    {
        Stand(_large, 60);
        _large.Collision.IsGrounded = true;
        _small.BoxLeft = 64;
        _small.BoxTop = _large.BoxTop - _small.Height;
        _small.Velocity.Y = 64;

        Separate(Box(_small), Box(_large));

        Assert.True(_small.Collision.IsGrounded);
        Assert.Equal(0, _small.Velocity.Y);
    }

    [Fact]
    public void AirborneBodiesShareVerticalSpeedByHeight()
    {
        _large.BoxLeft = 60;
        _large.BoxTop = 50;
        _small.BoxLeft = 64;
        _small.BoxTop = 50 - _small.Height;
        var smallBefore = Box(_small);
        var largeBefore = Box(_large);
        _small.Velocity.Y = 620;
        _small.AddSubpixels(0, 620);

        Separate(smallBefore, largeBefore);

        // Heights 24 and 38: 620 * 24 / 62.
        Assert.Equal(240, _small.Velocity.Y);
        Assert.Equal(240, _large.Velocity.Y);
        Assert.False(_small.Collision.IsGrounded);
        AssertNoOverlap();
    }

    private void Separate(PixelRect smallBefore, PixelRect largeBefore) =>
        new SeparateBodies(new FindSolidTiles(new FindTileType(_map))).Execute(_small, smallBefore, _large, largeBefore);

    private void AssertNoOverlap() => Assert.False(
        _small.BoxLeft < _large.BoxRight && _large.BoxLeft < _small.BoxRight
        && _small.BoxTop < _large.BoxBottom && _large.BoxTop < _small.BoxBottom);

    private static void Stand(ICollidable body, int left)
    {
        body.BoxLeft = left;
        body.BoxTop = FloorTop - body.Height;
    }

    private static PixelRect Box(IBounded body) => new(body.BoxLeft, body.BoxTop, body.Width, body.Height);

    private static int Total(IMovable body) => body.Position.X * IMovable.SubpixelsPerPixel + body.Subpixel.X;
}
