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
            _map.SetSolid(x, y: FloorRow);
        }
    }

    [Fact]
    public void LeavesBodiesThatDoNotOverlapAlone()
    {
        Stand(body: _small, left: 40);
        Stand(body: _large, left: 60);

        Separate(smallBefore: Box(_small), largeBefore: Box(_large));

        Assert.Equal(expected: 40, actual: _small.BoxLeft);
        Assert.Equal(expected: 60, actual: _large.BoxLeft);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void AMovingSmallBodyIsSlowedByTheLargeOnesShareOfTheWidth(int direction)
    {
        Stand(body: _small, left: direction > 0 ? 48 : 80);
        Stand(body: _large, left: 60);
        var smallBefore = Box(_small);
        var largeBefore = Box(_large);
        var start = Total(_small);
        var largeStart = Total(_large);
        _small.AddSubpixels(amountX: direction * 320, amountY: 0);

        Separate(smallBefore, largeBefore);

        // 320 subpixels shared by widths 12 and 20: both move 120, so the boxes stay flush.
        Assert.Equal(expected: start + direction * 120, actual: Total(_small));
        Assert.Equal(expected: largeStart + direction * 120, actual: Total(_large));
        AssertNoOverlap();
    }

    [Fact]
    public void AMovingLargeBodyKeepsMoreOfItsSpeed()
    {
        Stand(body: _small, left: 48);
        Stand(body: _large, left: 60);
        var smallBefore = Box(_small);
        var largeBefore = Box(_large);
        var start = Total(_large);
        _large.AddSubpixels(amountX: -320, amountY: 0);

        Separate(smallBefore, largeBefore);

        Assert.Equal(expected: start - 200, actual: Total(_large));
        AssertNoOverlap();
    }

    [Fact]
    public void KeepsTheHorizontalVelocity()
    {
        Stand(body: _small, left: 48);
        Stand(body: _large, left: 60);
        var smallBefore = Box(_small);
        _small.Velocity.X = 383;
        _small.AddSubpixels(amountX: 383, amountY: 0);

        Separate(smallBefore, largeBefore: Box(_large));

        Assert.Equal(expected: 383, actual: _small.Velocity.X);
        Assert.Equal(expected: 0, actual: _large.Velocity.X);
    }

    [Fact]
    public void ABodyAgainstAWallCannotBePushedIntoIt()
    {
        _map.SetSolid(x: 5, y: FloorRow - 1); // Left edge at x = 80.
        Stand(body: _large, left: 60);
        Stand(body: _small, left: 48);
        var smallBefore = Box(_small);
        var largeBefore = Box(_large);
        _small.AddSubpixels(amountX: 383, amountY: 0);

        Separate(smallBefore, largeBefore);

        Assert.Equal(expected: 60, actual: _large.BoxLeft);
        Assert.Equal(expected: 48, actual: _small.BoxLeft);
        AssertNoOverlap();
    }

    [Fact]
    public void LandingOnAGroundedBodyStandsOnIt()
    {
        Stand(body: _large, left: 60);
        _large.Collision.IsGrounded = true;
        _small.BoxLeft = 64;
        _small.BoxTop = _large.BoxTop - _small.Height - 1;
        var smallBefore = Box(_small);
        _small.Velocity.Y = 765;
        _small.AddSubpixels(amountX: 0, amountY: 765);

        Separate(smallBefore, largeBefore: Box(_large));

        Assert.Equal(expected: _large.BoxTop, actual: _small.BoxBottom);
        Assert.Equal(expected: FloorTop, actual: _large.BoxBottom);
        Assert.Equal(expected: 0, actual: _small.Velocity.Y);
        Assert.Equal(expected: 0, actual: _small.Subpixel.Y);
        Assert.True(_small.Collision.IsGrounded);
    }

    [Fact]
    public void RestingOnAGroundedBodyCountsAsGrounded()
    {
        Stand(body: _large, left: 60);
        _large.Collision.IsGrounded = true;
        _small.BoxLeft = 64;
        _small.BoxTop = _large.BoxTop - _small.Height;
        _small.Velocity.Y = 64;

        Separate(smallBefore: Box(_small), largeBefore: Box(_large));

        Assert.True(_small.Collision.IsGrounded);
        Assert.Equal(expected: 0, actual: _small.Velocity.Y);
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
        _small.AddSubpixels(amountX: 0, amountY: 620);

        Separate(smallBefore, largeBefore);

        // Heights 24 and 38: 620 * 24 / 62.
        Assert.Equal(expected: 240, actual: _small.Velocity.Y);
        Assert.Equal(expected: 240, actual: _large.Velocity.Y);
        Assert.False(_small.Collision.IsGrounded);
        AssertNoOverlap();
    }

    private void Separate(PixelRect smallBefore, PixelRect largeBefore) =>
        new SeparateBodies(new FindSolidTiles(_map.TypeFinder())).Execute(
            first: _small,
            firstBefore: smallBefore,
            second: _large,
            secondBefore: largeBefore
        );

    private void AssertNoOverlap() => Assert.False(
        _small.BoxLeft < _large.BoxRight && _large.BoxLeft < _small.BoxRight
        && _small.BoxTop < _large.BoxBottom && _large.BoxTop < _small.BoxBottom);

    private static void Stand(ICollidable body, int left)
    {
        body.BoxLeft = left;
        body.BoxTop = FloorTop - body.Height;
    }

    private static PixelRect Box(IBounded body) => new(X: body.BoxLeft, Y: body.BoxTop, body.Width, body.Height);

    private static int Total(IMovable body) => body.Position.X * IMovable.SubpixelsPerPixel + body.Subpixel.X;

    [Fact]
    public void ABodyAlreadyInATileIsPushedAsIfItWereNotThere()
    {
        var map = TestTileMaps.Open();
        for (var x = 0; x < 10; x++)
        {
            map.SetSolid(x, y: 2);
        }

        // Both boxes are 4 px into the ceiling, which ends at 48.
        var left = new Player { BoxLeft = 60, BoxTop = 44 };
        var right = new Player { BoxLeft = 68, BoxTop = 44 };
        var leftBefore = new PixelRect(X: 58, Y: 44, left.Width, left.Height);
        var rightBefore = new PixelRect(X: 70, Y: 44, right.Width, right.Height);

        new SeparateBodies(new FindSolidTiles(map.TypeFinder())).Execute(
            first: left,
            firstBefore: leftBefore,
            second: right,
            secondBefore: rightBefore
        );

        Assert.Equal(expected: (58, 70), actual: (left.BoxLeft, right.BoxLeft));
    }
}
