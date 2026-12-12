using Beacon.Core.Tests.Commands.Simulation;

namespace Beacon.Core.Tests.Commands.Animation;

public sealed class HitOrcWithPlayerAttackTests : StepSimulationFixture
{
    private readonly Orc _orc;
    private readonly ActorSprite _playerSprite;

    public HitOrcWithPlayerAttackTests()
    {
        _orc = _provider.GetRequiredService<Orc>();
        _playerSprite = _provider.GetRequiredService<ActorSprite>();

        // The player's art spans x 38..54 at the start; the attack frame's weapon box covers x 50..60.
        var idle = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 16, Height: 32),
            Hitbox: new PixelRect(X: 2, Y: 8, Width: 12, Height: 24),
            Origin: new PixelPoint(X: 8, Y: 32)
        );
        var attack = idle with { SecondaryHitbox = new PixelRect(X: 12, Y: 10, Width: 10, Height: 10) };
        _playerSprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
            {
                [PlayerAnimations.Idle] = [[idle]],
                [PlayerAnimations.Attack] = [[attack, attack, attack, attack]],
            }),
        ];
        _playerSprite.Animation = PlayerAnimations.Idle;

        var orcFrame = TestSpriteSheets.OrcFrame;
        _orc.Sprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
            {
                [EnemyAnimations.Idle] = [[orcFrame]],
                [EnemyAnimations.Hurt] = [[orcFrame, orcFrame]],
            }),
        ];
        _orc.Sprite.Animation = EnemyAnimations.Idle;
        _orc.BoxLeft = 55;
        _orc.BoxTop = FloorTop - _orc.Height;
        Step(); // settle on the floor
    }

    private void Swing()
    {
        _input.AttackPressed = true;
        Step(); // the attack frame is selected at the end of this step
    }

    [Fact]
    public void AnAttackBoxOverlappingTheOrcMakesItHurtAndKnocksItBackAwayFromThePlayer()
    {
        var startX = _orc.Position.X;

        Swing();
        Step(3);

        Assert.Equal(expected: EnemyAnimations.Hurt, actual: _orc.Sprite.Animation);
        Assert.True(_orc.Position.X > startX);
    }

    [Fact]
    public void AnOrcLeftOfThePlayerIsKnockedLeft()
    {
        _player.BoxLeft = 80;
        _player.FacingLeft = true;
        _orc.BoxLeft = 60;
        var startX = _orc.Position.X;

        Swing();
        Step(3);

        Assert.Equal(expected: EnemyAnimations.Hurt, actual: _orc.Sprite.Animation);
        Assert.True(_orc.Position.X < startX);
    }

    [Fact]
    public void TouchingBodiesWithoutAnAttackDoNothing()
    {
        _player.BoxLeft = _orc.BoxLeft - _player.Width;
        var startX = _orc.Position.X;

        Step(5);

        Assert.Equal(expected: EnemyAnimations.Idle, actual: _orc.Sprite.Animation);
        Assert.Equal(expected: startX, actual: _orc.Position.X);
    }

    [Fact]
    public void OneSwingKnocksTheOrcBackOnlyOnce()
    {
        var startX = _orc.Position.X;

        Swing();
        Step(3); // the orc is hit on the first of these
        var afterThree = _orc.Position.X - startX;
        Step(20);

        var total = _orc.Position.X - startX;
        Assert.True(afterThree > 0);
        Assert.InRange(
            actual: total,
            low: 1,
            high: KnockbackBehavior.KnockbackSteps * KnockbackBehavior.KnockbackSpeed / IMovable.SubpixelsPerPixel + 1
        );
        Assert.Equal(expected: 0, actual: _orc.KnockbackStepsLeft);
    }

    [Fact]
    public void ANewSwingHurtsTheOrcAgainAndRestartsHurt()
    {
        Swing();
        Step(60); // the swing and the hurt are over
        Assert.Equal(expected: EnemyAnimations.Idle, actual: _orc.Sprite.Animation);
        _orc.BoxLeft = 55;
        var before = _orc.Position.X;

        Swing();
        Step(5);

        Assert.Equal(expected: EnemyAnimations.Hurt, actual: _orc.Sprite.Animation);
        Assert.True(_orc.Position.X > before);
    }

    [Fact]
    public void AHitDuringHurtRestartsIt()
    {
        Swing();
        Step(2);
        _orc.Sprite.Frame = 1;
        _playerSprite.Animation = PlayerAnimations.Idle;
        _orc.BoxLeft = 55; // back within reach

        Swing();
        Step();

        Assert.Equal(expected: (EnemyAnimations.Hurt, 0), actual: (_orc.Sprite.Animation, _orc.Sprite.Frame));
    }

    [Fact]
    public void KickbackNextToAWallLeavesTheOrcAtTheWall()
    {
        var wallTile = 4;
        for (var y = 0; y < 10; y++)
        {
            Solid(x: wallTile, y);
        }

        _orc.BoxLeft = wallTile * TileMap.TileSize - _orc.Width - 2;
        _player.BoxLeft = _orc.BoxLeft - 6;
        _player.BoxTop = FloorTop - _player.Height;

        Swing();
        Step(20);

        Assert.Equal(expected: wallTile * TileMap.TileSize, actual: _orc.BoxRight);
    }

    [Fact]
    public void HurtEndsInIdle()
    {
        Swing();
        Step(3);
        Assert.Equal(expected: EnemyAnimations.Hurt, actual: _orc.Sprite.Animation);

        Step(30);

        Assert.Equal(expected: EnemyAnimations.Idle, actual: _orc.Sprite.Animation);
    }

    [Fact]
    public void AHitStartsTheOrcsHurtFlashAndNotThePlayers()
    {
        Swing();
        Step(3);

        Assert.InRange(actual: _orc.Sprite.HurtFlashStepsLeft, low: 1, high: ActorSprite.HurtFlashSteps);
        Assert.Equal(expected: 0, actual: _playerSprite.HurtFlashStepsLeft);
    }

    [Fact]
    public void ANewHitRestartsTheHurtFlash()
    {
        _orc.Sprite.HurtFlashStepsLeft = 5;

        Swing();
        Step(3);

        Assert.True(_orc.Sprite.HurtFlashStepsLeft > 5);
    }
}
