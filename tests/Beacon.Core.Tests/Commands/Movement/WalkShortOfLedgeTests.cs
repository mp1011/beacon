namespace Beacon.Core.Tests.Commands.Movement;

public class WalkShortOfLedgeTests
{
    private const int Acceleration = 8;

    private readonly TileMap _map = TestTileMaps.Open();
    private readonly Scittertooth _scittertooth = new() { MoveSpeed = 150 };
    private readonly WalkShortOfLedge _walk;

    public WalkShortOfLedgeTests()
    {
        for (var x = 0; x < 4; x++)
        {
            _map.SetSolid(x, y: 10);
        }

        _walk = new WalkShortOfLedge(
            new AccelerateWalk(),
            new CalculateStoppingDistance(),
            new IsLedgeAhead(
                findSolidTiles: new FindSolidTiles(_map.TypeFinder()),
                findPlatformTops: _map.PlatformFinder()
            )
        );
        _scittertooth.BoxTop = 10 * TileMap.TileSize - _scittertooth.Height;
    }

    [Fact]
    public void OverFirmGroundItAcceleratesAndReportsNothing()
    {
        _scittertooth.BoxLeft = 0;

        var stoppedFrom = _walk.Execute(walker: _scittertooth, direction: 1, acceleration: Acceleration);

        Assert.Equal(expected: (0, Acceleration), actual: (stoppedFrom, _scittertooth.Velocity.X));
    }

    [Fact]
    public void AtTheEdgeItWillNotSpeedUpAndReportsTheDirection()
    {
        _scittertooth.BoxLeft = 4 * TileMap.TileSize - _scittertooth.Width;

        var stoppedFrom = _walk.Execute(walker: _scittertooth, direction: 1, acceleration: Acceleration);

        Assert.Equal(expected: (1, 0), actual: (stoppedFrom, _scittertooth.Velocity.X));
    }
}
