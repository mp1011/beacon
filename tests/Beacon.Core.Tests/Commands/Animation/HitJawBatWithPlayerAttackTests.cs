using Beacon.Core.Tests.Commands.Simulation;

namespace Beacon.Core.Tests.Commands.Animation;

public sealed class HitJawBatWithPlayerAttackTests : StepSimulationFixture
{
    private readonly JawBat _jawBat;
    private readonly ActorSprite _playerSprite;

    public HitJawBatWithPlayerAttackTests()
    {
        _jawBat = _provider.AddJawBat();
        _playerSprite = _provider.GetRequiredService<ActorSprite>();
        _playerSprite.Sheets = [TestSpriteSheets.Swinging()];
        _playerSprite.Animation = PlayerAnimations.Attack;
        TestSpriteSheets.PutInTheSwing(_jawBat, _player);
    }

    /// <summary>The player's attack on every bat in the roster, as <see cref="ResolveAttacks"/> runs it.</summary>
    private void Hit()
    {
        var hit = _provider.GetRequiredService<HitJawBatWithPlayerAttack>();
        foreach (var jawBat in _provider.GetRequiredService<EnemyRoster>().JawBats)
        {
            hit.Execute(jawBat);
        }
    }

    private (int Health, int Flash, bool Pending) Outcome() =>
        (_jawBat.Health, _jawBat.Sprite.HurtFlashStepsLeft, _jawBat.PendingKnockbackDirection != 0);

    private (int Health, int Flash, bool Pending) Untouched() => (_jawBat.Health, 0, false);

    [Theory]
    [InlineData(PlayerAnimations.Attack)]
    [InlineData(PlayerAnimations.CrouchAttack)]
    public void AHitDamagesFlashesAndHurtsTheBat(string attack)
    {
        _playerSprite.Animation = attack;

        Hit();

        Assert.Equal(
            expected: (_jawBat.MaxHealth - _player.DamageStrength, ActorSprite.HurtFlashSteps, true),
            actual: Outcome()
        );
    }

    [Theory]
    [InlineData(2f)]
    [InlineData(0.5f)]
    [InlineData(0f)]
    public void ASwordHitsDamageIsScaledWhereTheBatStands(float multiplier)
    {
        _provider.GetRequiredService<DarkLevelBands>().Bands = TestDamage.Everywhere(multiplier).Bands;

        Hit();

        Assert.Equal(expected: _jawBat.MaxHealth - (int)(_player.DamageStrength * multiplier), actual: _jawBat.Health);
    }

    [Fact]
    public void AnAbsorbedHitCannotKillButStillFlashesAndHurts()
    {
        _provider.GetRequiredService<DarkLevelBands>().Bands = TestDamage.Everywhere(0).Bands;
        _jawBat.Health = 1;

        Hit();

        Assert.Equal(expected: (1, ActorSprite.HurtFlashSteps, true), actual: Outcome());
    }

    [Fact]
    public void OneSwingHitsOnceEvenAfterTheFlashEnds()
    {
        Hit();
        _jawBat.Sprite.HurtFlashStepsLeft = 0;

        Hit();

        Assert.Equal(expected: _jawBat.MaxHealth - _player.DamageStrength, actual: _jawBat.Health);
    }

    [Fact]
    public void ASwingThatAlreadyHitTheOrcStillHitsTheBat()
    {
        _player.EnemiesHitBySwing.Add(new Orc());

        Hit();

        Assert.True(_jawBat.Health < _jawBat.MaxHealth);
    }

    [Fact]
    public void OneSwingHitsEveryBatInReachOnceAndLeavesTheOthersAlone()
    {
        var second = _provider.AddJawBat();
        TestSpriteSheets.PutInTheSwing(jawBat: second, _player);
        var far = _provider.AddJawBat();
        far.Position.X = _player.Position.X + 500;

        Hit();
        Hit();
        second.Sprite.HurtFlashStepsLeft = 0;
        Hit();

        var expected = _jawBat.MaxHealth - _player.DamageStrength;
        Assert.Equal(
            expected: (expected, second.MaxHealth - _player.DamageStrength, far.MaxHealth),
            actual: (_jawBat.Health, second.Health, far.Health)
        );
    }

    [Fact]
    public void OneSwingHitsAnOrcAndABatEachOnceOverSeveralSteps()
    {
        var orc = _provider.AddOrc();
        orc.Position.X = _jawBat.Position.X;
        orc.Position.Y = _jawBat.Position.Y;
        orc.PainChance = 0;
        var hitOrc = _provider.GetRequiredService<HitOrcWithPlayerAttack>();

        for (var step = 0; step < 3; step++)
        {
            hitOrc.Execute(orc);
            Hit();
            orc.Sprite.HurtFlashStepsLeft = 0;
            _jawBat.Sprite.HurtFlashStepsLeft = 0;
        }

        Assert.Equal(
            expected: (_jawBat.MaxHealth - _player.DamageStrength, orc.MaxHealth - _player.DamageStrength),
            actual: (_jawBat.Health, orc.Health)
        );
    }

    [Fact]
    public void AFlashingBatIsNotHit()
    {
        _jawBat.Sprite.HurtFlashStepsLeft = 1;
        var health = _jawBat.Health;

        Hit();

        Assert.Equal(expected: (health, 1, false), actual: Outcome());
    }

    [Fact]
    public void ADeadBatIsNotHit()
    {
        _jawBat.Health = 0;
        var before = Untouched();

        Hit();

        Assert.Equal(expected: before, actual: Outcome());
    }

    [Fact]
    public void AnAttackThatMissesDoesNothing()
    {
        _jawBat.Position.X += 10 * TileMap.TileSize;
        var before = Untouched();

        Hit();

        Assert.Equal(expected: before, actual: Outcome());
    }

    [Fact]
    public void TouchingWithoutAnAttackDoesNothing()
    {
        _playerSprite.Animation = PlayerAnimations.Idle;
        var before = Untouched();

        Hit();

        Assert.Equal(expected: before, actual: Outcome());
    }
}
