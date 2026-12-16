namespace Beacon.Core.Tests.Integration;

/// <summary>The real enemy machines, stepped near a lit Beacon.</summary>
public class DarkLevelZeroTests
{
    private const int Steps = 120;

    private readonly TestLevelZero _level = new();
    private readonly Player _player = new();
    private readonly Orc _orc = new() { MaxStamina = 100 };

    public DarkLevelZeroTests() => _orc.StaminaCosts[EnemyActions.Attack] = 40;

    private RunEnemyBehavior OrcStep()
    {
        _orc.InitialState = TestOrcBehaviors.Graph(_player).Execute();
        return TestEnemyBehaviors.Run(TestRosters.Of(_orc), _level.Map, _level.Bands, light: _level.Light);
    }

    private void PlacePlayerBeside(int tileX)
    {
        _player.BoxLeft = tileX * TileMap.TileSize;
        _player.BoxTop = _orc.BoxBottom - _player.Height;
    }

    [Fact]
    public void AnOrcWithinTheKillDistanceDiesInOneStep()
    {
        TestLevelZero.Place(enemy: _orc, tileX: 2, tileY: 0);
        var step = OrcStep();

        step.Execute();

        Assert.True(_orc.IsDead());
        Assert.Equal(expected: EnemyAnimations.Dead, actual: _orc.Sprite.Animation);
    }

    [Fact]
    public void AJawBatWithinTheKillDistanceStartsItsDeathFall()
    {
        var jawBat = new JawBat();
        TestLevelZero.Place(enemy: jawBat, tileX: 2, tileY: 0);
        jawBat.InitialState = TestJawBatBehaviors.Graph(_player, _level.Map).Execute();
        var step = TestEnemyBehaviors.Run(TestRosters.OfJawBats(jawBat), _level.Map, _level.Bands, light: _level.Light);

        step.Execute();

        Assert.True(jawBat.IsDead());
        Assert.Equal(expected: EnemyAnimations.Dead, actual: jawBat.Sprite.Animation);
    }

    [Fact]
    public void AnOrcChasingTowardTheBeaconEndsFurtherFromIt()
    {
        TestLevelZero.Place(enemy: _orc, tileX: 7, tileY: 0);
        PlacePlayerBeside(tileX: 4);
        var step = OrcStep();
        var start = _level.DistanceOf(_orc);

        for (var i = 0; i < 10; i++)
        {
            step.Execute();
            _orc.AddSubpixels(amountX: _orc.Velocity.X, amountY: 0);
        }

        Assert.True(_level.DistanceOf(_orc) > start);
    }

    [Fact]
    public void AnOrcInLevelOneGetsNoPush()
    {
        TestLevelZero.Place(enemy: _orc, tileX: TestLevelZero.Bound + 3, tileY: 0);
        PlacePlayerBeside(tileX: TestLevelZero.Bound);
        var step = OrcStep();

        step.Execute();

        Assert.Equal(expected: -_orc.MoveSpeed, actual: _orc.Velocity.X);
    }

    [Fact]
    public void AnOrcInLevelZeroNeverAttacks()
    {
        TestLevelZero.Place(enemy: _orc, tileX: 6, tileY: 0);
        PlacePlayerBeside(tileX: 6);
        var step = OrcStep();

        for (var i = 0; i < Steps; i++)
        {
            step.Execute();
            Assert.NotEqual(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);
        }
    }
}
