using Beacon.Core.Tests.Commands.Simulation;

namespace Beacon.Core.Tests.Commands.Animation;

public sealed class HurtPlayerWithJawBatBiteTests : StepSimulationFixture
{
    private readonly JawBat _jawBat;
    private readonly ActorSprite _playerSprite;
    private readonly PlayerVitals _vitals;

    public HurtPlayerWithJawBatBiteTests()
    {
        _jawBat = _provider.GetRequiredService<JawBat>();
        _playerSprite = _provider.GetRequiredService<ActorSprite>();
        _vitals = _provider.GetRequiredService<PlayerVitals>();
        _jawBat.Sprite.Sheets = [TestSpriteSheets.FlyingAndBiting()];
        _jawBat.Sprite.Animation = EnemyAnimations.Attack;
        _jawBat.Sprite.Frame = JawBat.BiteHoldFrame;
        _jawBat.Position.X = _player.Position.X;
        _jawBat.Position.Y = _player.BoxTop;
    }

    [Fact]
    public void OpenJawsOnThePlayerHurtThemAndStartTheFlash()
    {
        Bite();

        Assert.Equal(expected: _vitals.MaxHealth - _jawBat.BiteDamage, actual: _vitals.Health);
        Assert.Equal(expected: PlayerAnimations.Hurt, actual: _playerSprite.Animation);
        Assert.Equal(expected: ActorSprite.HurtFlashSteps, actual: _playerSprite.HurtFlashStepsLeft);
        Assert.True(_jawBat.AttackHitRegistered);
    }

    [Fact]
    public void OneBiteHurtsOnce()
    {
        Bite();
        _playerSprite.HurtFlashStepsLeft = 0;

        Bite();

        Assert.Equal(expected: _vitals.MaxHealth - _jawBat.BiteDamage, actual: _vitals.Health);
    }

    [Fact]
    public void AFlashingPlayerTakesNoBiteDamage()
    {
        _playerSprite.HurtFlashStepsLeft = 1;

        Bite();

        Assert.Equal(expected: _vitals.MaxHealth, actual: _vitals.Health);
        Assert.False(_jawBat.AttackHitRegistered);
    }

    [Fact]
    public void JawsNotYetOpenDoNothing()
    {
        _jawBat.Sprite.Frame = 0;

        Bite();

        Assert.Equal(expected: _vitals.MaxHealth, actual: _vitals.Health);
    }

    [Fact]
    public void ABiteThatMissesDoesNothing()
    {
        _jawBat.Position.X += 5 * TileMap.TileSize;

        Bite();

        Assert.Equal(expected: _vitals.MaxHealth, actual: _vitals.Health);
    }

    [Fact]
    public void ABatJustHitDoesNotLandItsBite()
    {
        _jawBat.PendingKnockbackDirection = 1;

        Bite();

        Assert.Equal(expected: _vitals.MaxHealth, actual: _vitals.Health);
    }

    private void Bite() => _provider.GetRequiredService<HurtPlayerWithJawBatBite>().Execute();
}
