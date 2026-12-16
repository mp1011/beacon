namespace Beacon.Core.Tests.Commands.Behavior;

public class RepelEnemyFromBeaconTests
{
    private readonly TestLevelZero _level = new();
    private readonly Orc _orc = new();
    private readonly JawBat _jawBat = new();

    private void Repel(IEnemy enemy, int tileX, int tileY = 0)
    {
        TestLevelZero.Place(enemy, tileX, tileY);
        new RepelEnemyFromBeacon(
            darkLevelBands: _level.Bands,
            measureLightDistance: _level.Distance,
            findTileType: _level.Map.TypeFinder()
        ).Execute(enemy);
    }

    [Theory]
    [InlineData(5, TestLevelZero.PushSpeed)]
    [InlineData(-5, -TestLevelZero.PushSpeed)]
    public void PushesAnEnemyAwayFromTheBeacon(int tileX, int expected)
    {
        Repel(enemy: _orc, tileX);

        Assert.Equal(expected, actual: _orc.Velocity.X);
    }

    [Fact]
    public void LeavesAWalkersVerticalSpeedAlone()
    {
        _orc.Velocity.Y = 64;

        Repel(enemy: _orc, tileX: 3, tileY: -4);

        Assert.Equal(expected: 64, actual: _orc.Velocity.Y);
    }

    [Theory]
    [InlineData(-5, -TestLevelZero.PushSpeed)]
    [InlineData(5, TestLevelZero.PushSpeed)]
    public void PushesAFlyerVerticallyToo(int tileY, int expected)
    {
        Repel(enemy: _jawBat, tileX: 3, tileY: tileY);

        Assert.Equal(
            expected: (TestLevelZero.PushSpeed, expected),
            actual: (_jawBat.Velocity.X, _jawBat.Velocity.Y)
        );
    }

    [Fact]
    public void HoldsAWalkerWhoseWayAwayIsAWall()
    {
        _level.Map.SetSolid(x: 6, y: 0);
        _orc.Velocity.X = -100;

        Repel(enemy: _orc, tileX: 5);

        Assert.Equal(expected: 0, actual: _orc.Velocity.X);
    }

    [Fact]
    public void DoesNotPushAnEnemyOutsideLevelZero()
    {
        _orc.Velocity.X = -100;

        Repel(enemy: _orc, tileX: TestLevelZero.Bound + 1);

        Assert.Equal(expected: -100, actual: _orc.Velocity.X);
    }

    [Fact]
    public void DoesNotPushACorpse()
    {
        _orc.Health = 0;

        Repel(enemy: _orc, tileX: 5);

        Assert.Equal(expected: 0, actual: _orc.Velocity.X);
    }

    [Fact]
    public void DoesNotPushWhenLevelZeroHasNoBound()
    {
        _level.Bands.Bands = [new(UpToDistance: null, StaminaLimit: 0)];

        Repel(enemy: _orc, tileX: 5);

        Assert.Equal(expected: 0, actual: _orc.Velocity.X);
    }
}
