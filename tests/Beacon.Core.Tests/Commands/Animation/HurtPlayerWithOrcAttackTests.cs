using Beacon.Core.Tests.Commands.Simulation;

namespace Beacon.Core.Tests.Commands.Animation;

public sealed class HurtPlayerWithOrcAttackTests : StepSimulationFixture
{
    private const int FrameSteps = SpriteSheet.DefaultFrameDuration;
    private readonly Orc _orc;
    private readonly ActorSprite _playerSprite;

    public HurtPlayerWithOrcAttackTests()
    {
        _orc = _provider.GetRequiredService<Orc>();
        _playerSprite = _provider.GetRequiredService<ActorSprite>();

        var pf = new SpriteFrame(new PixelRect(0, 0, 16, 32), new PixelRect(2, 8, 12, 24), new PixelPoint(8, 32));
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
        var frame = new SpriteFrame(new PixelRect(0, 0, 20, 38), new PixelRect(0, 0, 20, 38), new PixelPoint(10, 38));
        var swing = frame with { SecondaryHitbox = new PixelRect(12, 10, 10, 10) };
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
        Assert.Equal(PlayerAnimations.Hurt, _playerSprite.Animation);

        _player.BoxLeft = 250; // out of the orc's reach
        Step(3 * FrameSteps);
        Assert.Equal(PlayerAnimations.Idle, _playerSprite.Animation);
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

        Assert.Equal(1, starts);
    }

    [Fact]
    public void BodiesOverlappingWhileTheOrcIsIdleDoNothing()
    {
        _orc.Sprite.Sheets = [new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
        {
            [EnemyAnimations.Idle] = [[new SpriteFrame(new PixelRect(0, 0, 20, 38), new PixelRect(0, 0, 20, 38), new PixelPoint(10, 38)) { SecondaryHitbox = new PixelRect(0, 0, 20, 38) }]],
        })];
        OrcAt(45);

        Step(30);

        Assert.Equal(PlayerAnimations.Idle, _playerSprite.Animation);
    }

    [Fact]
    public void ASwingThatMissesDoesNotHurt()
    {
        OrcAt(30 + 3 * TileMap.TileSize / 2 + 40); // in aggro range but the weapon falls short
        _player.BoxLeft = 40;

        Step(5 * FrameSteps);

        Assert.NotEqual(PlayerAnimations.Hurt, _playerSprite.Animation);
    }
}
