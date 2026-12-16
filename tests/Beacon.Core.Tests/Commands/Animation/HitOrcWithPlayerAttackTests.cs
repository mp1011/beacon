using Beacon.Core.Tests.Commands.Simulation;

namespace Beacon.Core.Tests.Commands.Animation;

public sealed class HitOrcWithPlayerAttackTests : StepSimulationFixture
{
    private readonly Orc _orc;
    private readonly ActorSprite _playerSprite;

    public HitOrcWithPlayerAttackTests()
    {
        _orc = _provider.AddOrc();
        _provider.GetRequiredService<ParseKnockbackSettings>().Execute("""{ "speed": 300, "steps": 6 }""");
        _playerSprite = _provider.GetRequiredService<ActorSprite>();

        // The player's art spans x 38..54 at the start; the attack frame's weapon box covers x 50..60.
        var idle = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 16, Height: 32),
            Hitbox: new PixelRect(X: 2, Y: 8, Width: 12, Height: 24),
            Origin: new PixelPoint(X: 8, Y: 32)
        );
        var attack = idle with { DamageHitbox = new PixelRect(X: 12, Y: 10, Width: 10, Height: 10) };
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
        _orc.PainChance = 1; // every hit hurts, unless a test says otherwise
        Step(); // settle on the floor
    }

    /// <summary>Gives the orc a weak spot, in its frame's pixels. The frame is 20 wide, standing on its bottom centre.</summary>
    private void GiveTheOrcAWeakSpot(PixelRect weakspot)
    {
        var frame = TestSpriteSheets.OrcFrame with { WeakspotHitbox = weakspot };
        _orc.Sprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
            {
                [EnemyAnimations.Idle] = [[frame]],
                [EnemyAnimations.Walk] = [[frame]], // out of reach, it chases
                [EnemyAnimations.Hurt] = [[frame, frame]],
            }),
        ];
    }

    private sealed class FixedRoll(double roll) : Random
    {
        public override double NextDouble() => roll;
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
    public void OneSwingHitsEachOrcOverlappedOnceAndLeavesOthersAlone()
    {
        var second = _provider.AddOrc();
        second.Sprite.Sheets = _orc.Sprite.Sheets;
        second.BoxLeft = 57;
        second.BoxTop = FloorTop - second.Height;
        var far = _provider.AddOrc();
        far.BoxLeft = 400;
        far.BoxTop = FloorTop - far.Height;

        Swing();
        Step(20); // the damage box overlaps for several steps

        Assert.Equal(expected: _orc.MaxHealth - _player.DamageStrength, actual: _orc.Health);
        Assert.Equal(expected: second.MaxHealth - _player.DamageStrength, actual: second.Health);
        Assert.Equal(expected: far.MaxHealth, actual: far.Health);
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
            high: 6 * 300 / IMovable.SubpixelsPerPixel + 1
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
        _orc.Sprite.HurtFlashStepsLeft = 0; // vulnerable again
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
    public void AHitDeductsThePlayersDamageStrength()
    {
        Swing();
        Step(3);

        Assert.Equal(expected: _orc.MaxHealth - _player.DamageStrength, actual: _orc.Health);
    }

    [Fact]
    public void AFlashingOrcTakesNoDamageAndIsNotKnockedBack()
    {
        _orc.Sprite.HurtFlashStepsLeft = ActorSprite.HurtFlashSteps;
        var startX = _orc.Position.X;

        Swing();
        Step(2);

        Assert.Equal(
            expected: (_orc.MaxHealth, EnemyAnimations.Idle, startX),
            actual: (_orc.Health, _orc.Sprite.Animation, _orc.Position.X)
        );
    }

    [Fact]
    public void ADeadOrcCannotBeHit()
    {
        _orc.Health = 0;

        Swing();
        Step(3);

        Assert.Equal(expected: 0, actual: _orc.Sprite.HurtFlashStepsLeft);
        Assert.Equal(expected: 0, actual: _orc.PendingKnockbackDirection);
    }

    [Fact]
    public void AHitThatCausesNoPainStillDamagesAndFlashesTheOrcWithoutHurtingIt()
    {
        _orc.PainChance = 0;
        var startX = _orc.Position.X;

        Swing();
        Step(3);

        Assert.Equal(expected: _orc.MaxHealth - _player.DamageStrength, actual: _orc.Health);
        Assert.InRange(actual: _orc.Sprite.HurtFlashStepsLeft, low: 1, high: ActorSprite.HurtFlashSteps);
        Assert.Equal(expected: (EnemyAnimations.Idle, startX), actual: (_orc.Sprite.Animation, _orc.Position.X));
    }

    [Theory]
    [InlineData(2f)]
    [InlineData(0.5f)]
    [InlineData(0f)]
    public void ASwordHitsDamageIsScaledWhereTheOrcStands(float multiplier)
    {
        _provider.GetRequiredService<DarkLevelBands>().Bands = TestDamage.Everywhere(multiplier).Bands;

        Swing();
        Step(3);

        Assert.Equal(expected: _orc.MaxHealth - (int)(_player.DamageStrength * multiplier), actual: _orc.Health);
    }

    [Fact]
    public void AnAbsorbedHitCannotKillButStillFlashesAndKnocksBack()
    {
        _provider.GetRequiredService<DarkLevelBands>().Bands = TestDamage.Everywhere(0).Bands;
        _orc.Health = 1;
        var startX = _orc.Position.X;

        Swing();
        Step(3);

        Assert.Equal(expected: 1, actual: _orc.Health);
        Assert.InRange(actual: _orc.Sprite.HurtFlashStepsLeft, low: 1, high: ActorSprite.HurtFlashSteps);
        Assert.True(_orc.Position.X > startX);
    }

    [Theory]
    [InlineData(0.29, true)]
    [InlineData(0.3, false)]
    public void AHitHurtsOnlyWhenTheRollIsBelowThePainChance(double roll, bool hurts)
    {
        _orc.PainChance = 0.3;
        _playerSprite.Animation = PlayerAnimations.Attack;
        var hit = new HitOrcWithPlayerAttack(
            _player,
            _playerSprite,
            placeFrameHitbox: _provider.GetRequiredService<PlaceFrameHitbox>(),
            random: new FixedRoll(roll),
            damageEnemy: _provider.GetRequiredService<DamageEnemy>()
        );

        hit.Execute(_orc);

        Assert.True(_orc.Health < _orc.MaxHealth);
        Assert.Equal(expected: hurts, actual: _orc.PendingKnockbackDirection != 0);
    }

    [Fact]
    public void AHitOnTheWeakSpotAlwaysHurts()
    {
        _orc.PainChance = 0;
        GiveTheOrcAWeakSpot(new PixelRect(X: 0, Y: 16, Width: 20, Height: 8));

        Swing();
        Step(3);

        Assert.Equal(expected: EnemyAnimations.Hurt, actual: _orc.Sprite.Animation);
    }

    [Fact]
    public void AnAttackMissingTheWeakSpotIsLeftToThePainChance()
    {
        _orc.PainChance = 0;
        GiveTheOrcAWeakSpot(new PixelRect(X: 0, Y: 0, Width: 20, Height: 8)); // above the swing

        Swing();
        Step(3);

        Assert.True(_orc.Health < _orc.MaxHealth);
        Assert.Equal(expected: EnemyAnimations.Idle, actual: _orc.Sprite.Animation);
    }

    [Fact]
    public void AWeakSpotReachingPastTheBodyCanBeHitOnItsOwn()
    {
        _orc.PainChance = 0;
        _orc.BoxLeft = 62; // the body is out of reach of the swing
        GiveTheOrcAWeakSpot(new PixelRect(X: -4, Y: 16, Width: 28, Height: 8));

        Swing();
        Step(3);

        Assert.True(_orc.Health < _orc.MaxHealth);
        Assert.Equal(expected: EnemyAnimations.Hurt, actual: _orc.Sprite.Animation);
    }
}
