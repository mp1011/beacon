using Beacon.Core.Tests.Commands.Simulation;

namespace Beacon.Core.Tests.Behaviors;

/// <summary>Through the real orc machine, with the player in its sight.</summary>
public sealed class DeathBehaviorTests : StepSimulationFixture
{
    private readonly Orc _orc;

    public DeathBehaviorTests()
    {
        _orc = _provider.GetRequiredService<Orc>();
        var frame = TestSpriteSheets.OrcFrame;
        _orc.Sprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
            {
                [EnemyAnimations.Idle] = [[frame]],
                [EnemyAnimations.Walk] = [[frame, frame]],
                [EnemyAnimations.Attack] = [[frame, frame]],
                [EnemyAnimations.Hurt] = [[frame, frame]],
                [EnemyAnimations.Dead] = [[frame, frame, frame]],
            }),
        ];
        _orc.Sprite.Animation = EnemyAnimations.Idle;
        _orc.BoxLeft = 100;
        _orc.BoxTop = FloorTop - _orc.Height;
        Step(); // chasing
    }

    [Fact]
    public void AnOrcWithNoHealthLeftStopsAndDies()
    {
        _orc.Health = 0;

        Step();

        Assert.Equal(expected: (EnemyAnimations.Dead, 0), actual: (_orc.Sprite.Animation, _orc.Velocity.X));
    }

    [Fact]
    public void ADeadOrcStaysOnItsLastFrameAndNeverActsAgain()
    {
        _orc.Health = 0;
        Step();
        var x = _orc.Position.X;

        Step(10 * SpriteSheet.DefaultFrameDuration);
        _orc.PendingKnockbackDirection = 1;
        Step(3);

        Assert.Equal(
            expected: (EnemyAnimations.Dead, 2, x),
            actual: (_orc.Sprite.Animation, _orc.Sprite.Frame, _orc.Position.X)
        );
    }

    [Fact]
    public void AKillingHitGoesStraightToDeathWithoutKickback()
    {
        _orc.Health = 0;
        _orc.PendingKnockbackDirection = 1;
        var x = _orc.Position.X;

        Step(3);

        Assert.Equal(expected: (EnemyAnimations.Dead, x), actual: (_orc.Sprite.Animation, _orc.Position.X));
    }

    [Fact]
    public void ADeadOrcStillFallsOntoTheFloor()
    {
        _orc.BoxTop -= 20;
        _orc.Health = 0;

        Step(60);

        Assert.Equal(expected: FloorTop, actual: _orc.BoxBottom);
    }
}
