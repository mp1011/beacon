using Beacon.Core.Tests.Commands.Simulation;

namespace Beacon.Core.Tests.Commands.Animation;

public sealed class HitJawBatWithPlayerAttackTests : StepSimulationFixture
{
    private readonly JawBat _jawBat;
    private readonly ActorSprite _playerSprite;

    public HitJawBatWithPlayerAttackTests()
    {
        _jawBat = _provider.GetRequiredService<JawBat>();
        _playerSprite = _provider.GetRequiredService<ActorSprite>();
        _playerSprite.Sheets = [TestSpriteSheets.Swinging()];
        _playerSprite.Animation = PlayerAnimations.Attack;
        TestSpriteSheets.PutInTheSwing(_jawBat, _player);
    }

    private void Hit() => _provider.GetRequiredService<HitJawBatWithPlayerAttack>().Execute();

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
        _player.AttackHitRegistered = true;

        Hit();

        Assert.True(_jawBat.Health < _jawBat.MaxHealth);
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
