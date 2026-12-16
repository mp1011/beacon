using Beacon.Core.Tests.Commands.Simulation;

namespace Beacon.Core.Tests.Commands.Animation;

public sealed class HurtPlayerWithOrcAttackTests : StepSimulationFixture
{
    private const int FrameSteps = SpriteSheet.DefaultFrameDuration;
    private readonly Orc _orc;
    private readonly ActorSprite _playerSprite;
    private readonly PlayerVitals _vitals;

    public HurtPlayerWithOrcAttackTests()
    {
        _orc = _provider.AddOrc();
        _playerSprite = _provider.GetRequiredService<ActorSprite>();
        _vitals = _provider.GetRequiredService<PlayerVitals>();

        var pf = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 16, Height: 32),
            Hitbox: new PixelRect(X: 2, Y: 8, Width: 12, Height: 24),
            Origin: new PixelPoint(X: 8, Y: 32)
        );
        _playerSprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
            {
                [PlayerAnimations.Idle] = [[pf]],
                [PlayerAnimations.Hurt] = [[pf]],
            }),
        ];
        _playerSprite.Animation = PlayerAnimations.Idle;

        // Art faces right; the weapon box is on the right of the art (mirrored to the left when facing left).
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 20, Height: 38),
            Hitbox: new PixelRect(X: 0, Y: 0, Width: 20, Height: 38),
            Origin: new PixelPoint(X: 10, Y: 38)
        );
        var swing = frame with { DamageHitbox = new PixelRect(X: 12, Y: 10, Width: 10, Height: 10) };
        _orc.Sprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
            {
                [EnemyAnimations.Idle] = [[frame]],
                [EnemyAnimations.Walk] = [[frame, frame]],
                [EnemyAnimations.Attack] = [[frame, frame, swing, swing, frame]],
            }),
        ];
        _orc.Sprite.Animation = EnemyAnimations.Idle;
        _orc.BoxTop = FloorTop - _orc.Height;
    }

    // Player box is x 40..52 (centre 46). Facing left, the orc's weapon covers its box's left 8 px, from BoxLeft - 2... see below.
    private void OrcAt(int boxLeft)
    {
        _orc.BoxLeft = boxLeft;
        _orc.BoxTop = FloorTop - _orc.Height;
    }

    [Fact]
    public void AnOrcSwingTouchingThePlayerHurtsThemAndTheyReturnToIdle()
    {
        OrcAt(48);

        Step(2 * FrameSteps + 2);
        Assert.Equal(expected: PlayerAnimations.Hurt, actual: _playerSprite.Animation);

        _player.BoxLeft = 250; // out of the orc's reach
        Step(3 * FrameSteps);
        Assert.Equal(expected: PlayerAnimations.Idle, actual: _playerSprite.Animation);
    }

    [Fact]
    public void AnyOrcsSwingHurtsThePlayer()
    {
        var idler = _provider.AddOrc();
        idler.BoxLeft = 400;
        idler.BoxTop = FloorTop - idler.Height;
        OrcAt(48);

        Step(2 * FrameSteps + 2);

        Assert.Equal(expected: PlayerAnimations.Hurt, actual: _playerSprite.Animation);
    }

    [Fact]
    public void OneSwingHurtsOnce()
    {
        OrcAt(48);
        var starts = 0;
        var wasHurt = false;

        // Both weapon frames overlap; the hurt (one frame, 10 steps) ends within the swing.
        for (var i = 0; i < 4 * FrameSteps; i++)
        {
            Step();
            var hurt = _playerSprite.Animation == PlayerAnimations.Hurt;
            if (hurt && !wasHurt)
            {
                starts++;
            }

            wasHurt = hurt;
        }

        Assert.Equal(expected: 1, actual: starts);
    }

    [Fact]
    public void BodiesOverlappingWhileTheOrcIsIdleDoNothing()
    {
        _orc.Sprite.Sheets = [new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
        {
            [EnemyAnimations.Idle] = [[new SpriteFrame(
                Region: new PixelRect(X: 0, Y: 0, Width: 20, Height: 38),
                Hitbox: new PixelRect(X: 0, Y: 0, Width: 20, Height: 38),
                Origin: new PixelPoint(X: 10, Y: 38)
            ) { DamageHitbox = new PixelRect(
                X: 0,
                Y: 0,
                Width: 20,
                Height: 38
            ) }]],
        })];
        OrcAt(45);

        Step(30);

        Assert.Equal(expected: PlayerAnimations.Idle, actual: _playerSprite.Animation);
    }

    [Fact]
    public void ASwingThatMissesDoesNotHurt()
    {
        OrcAt(30 + 3 * TileMap.TileSize / 2 + 40); // in aggro range but the weapon falls short
        _player.BoxLeft = 40;

        Step(5 * FrameSteps);

        Assert.NotEqual(expected: PlayerAnimations.Hurt, actual: _playerSprite.Animation);
    }

    [Fact]
    public void BeingHurtStartsThePlayersHurtFlashAndNotTheOrcs()
    {
        OrcAt(48);

        Step(2 * FrameSteps + 2);

        Assert.InRange(actual: _playerSprite.HurtFlashStepsLeft, low: 1, high: ActorSprite.HurtFlashSteps);
        Assert.Equal(expected: 0, actual: _orc.Sprite.HurtFlashStepsLeft);
    }

    [Fact]
    public void ASwingThatMissesStartsNoHurtFlash()
    {
        OrcAt(30 + 3 * TileMap.TileSize / 2 + 40);

        Step(5 * FrameSteps);

        Assert.Equal(expected: 0, actual: _playerSprite.HurtFlashStepsLeft);
    }

    [Fact]
    public void AHitDeductsTheOrcsDamageStrength()
    {
        OrcAt(48);

        Step(2 * FrameSteps + 2);

        Assert.Equal(expected: _vitals.MaxHealth - _orc.DamageStrength, actual: _vitals.Health);
    }

    [Fact]
    public void AFlashingPlayerTakesNoDamageAndIsNotHurtAgain()
    {
        OrcAt(48);
        _playerSprite.HurtFlashStepsLeft = 10 * FrameSteps; // outlasts the swing

        Step(2 * FrameSteps + 2); // on the swing

        Assert.Equal(expected: _vitals.MaxHealth, actual: _vitals.Health);
        Assert.Equal(expected: PlayerAnimations.Idle, actual: _playerSprite.Animation);
    }

    [Fact]
    public void ADeadOrcHurtsNobody()
    {
        OrcAt(48);
        _orc.Health = 0;

        Step(5 * FrameSteps);

        Assert.Equal(expected: _vitals.MaxHealth, actual: _vitals.Health);
    }
}
