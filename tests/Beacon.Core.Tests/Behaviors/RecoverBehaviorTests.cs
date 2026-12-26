namespace Beacon.Core.Tests.Behaviors;

public class RecoverBehaviorTests
{
    private const int FloorRow = 10;

    private readonly TileMap _map = TestTileMaps.Open();
    private readonly JawBat _jawBat = new()
    {
        Velocity = { X = JawBatTuning.BitingSpeed },
        Sprite = { Animation = EnemyAnimations.Hurt },
    };

    public RecoverBehaviorTests()
    {
        _map.SetSolid(x: 2, y: FloorRow);
        _jawBat.Position.X = 40;
        _jawBat.Position.Y = FloorRow * TileMap.TileSize - 4;
    }

    private RecoverBehavior Behavior() => new(new FindGroundBelow(_map.ShapeFinder()), new FlapWings());

    [Fact]
    public void AimsStraightUpToTheRecoverHeightAboveTheGroundAndFlies()
    {
        Behavior().OnStateEnter(_jawBat);

        Assert.Equal(
            expected: new PixelPoint(X: 40, Y: FloorRow * TileMap.TileSize - JawBatTuning.RecoverHeight),
            actual: _jawBat.TargetPosition
        );
        Assert.Equal(expected: EnemyAnimations.Flying, actual: _jawBat.Sprite.Animation);
        Assert.True(_jawBat.Sprite.Loops);
        Assert.Equal(expected: 0, actual: _jawBat.Velocity.X);
    }

    [Fact]
    public void KeepsItsTargetAsItClimbs()
    {
        var behavior = Behavior();
        behavior.OnStateEnter(_jawBat);
        var target = _jawBat.TargetPosition;
        _jawBat.Position.Y -= TileMap.TileSize;

        behavior.OnStateUpdate(_jawBat);

        Assert.Equal(expected: target, actual: _jawBat.TargetPosition);
    }

    [Fact]
    public void FlapsOnTheStepItEntersAndOnEveryStepAfter()
    {
        var jawBat = OnTheFlapFrame();

        var recover = Behavior();
        recover.OnStateEnter(jawBat);
        var onEntry = jawBat.Velocity.Y;
        jawBat.Velocity.Y = 0;
        jawBat.HasFlapped = false;
        recover.OnStateUpdate(jawBat);

        Assert.Equal(expected: (-jawBat.FlapBoost, -jawBat.FlapBoost), actual: (onEntry, jawBat.Velocity.Y));
    }

    private static JawBat OnTheFlapFrame() => new()
    {
        Sprite = { Sheets = [TestSpriteSheets.Flying()], Animation = EnemyAnimations.Flying, Frame = JawBat.FlapFrame },
    };
}
