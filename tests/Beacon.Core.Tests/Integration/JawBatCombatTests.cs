namespace Beacon.Core.Tests.Integration;

/// <summary>The player fighting the JawBat, played out through the simulation.</summary>
public sealed class JawBatCombatTests : StepSimulationFixture
{
    private readonly JawBat _jawBat;
    private readonly ActorSprite _playerSprite;
    private readonly PlayerVitals _vitals;

    public JawBatCombatTests()
    {
        _jawBat = _provider.AddJawBat();
        _playerSprite = _provider.GetRequiredService<ActorSprite>();
        _vitals = _provider.GetRequiredService<PlayerVitals>();
        _playerSprite.Sheets = [TestSpriteSheets.Swinging()];
        _playerSprite.Animation = PlayerAnimations.Idle;
        _jawBat.Sprite.Sheets =
        [
            TestSpriteSheets.FlyingAndBiting(),
            TestSpriteSheets.Of(EnemyAnimations.Hurt, TestSpriteSheets.OrcFrame, TestSpriteSheets.OrcFrame),
            TestSpriteSheets.Of(EnemyAnimations.Dead, TestSpriteSheets.OrcFrame, TestSpriteSheets.OrcFrame),
        ];
        _jawBat.Sprite.Animation = EnemyAnimations.Flying;

        // The orc stays out of it.
        var orc = _provider.AddOrc();
        orc.Health = 0;
        orc.BoxLeft = 280;
        orc.BoxTop = FloorTop - orc.Height;
        _player.BoxLeft = 100;
        Step(); // settle on the floor
        TestSpriteSheets.PutInTheSwing(_jawBat, _player);
        _jawBat.SettleHere();
    }

    private void Swing()
    {
        _input.AttackPressed = true;
        Step(3);
    }

    private void StepUntil<TBehavior>()
    {
        for (var step = 0; step < 3 * FixedStepAccumulator.StepsPerSecond; step++)
        {
            if (_jawBat.CurrentState?.Behavior is TBehavior)
            {
                return;
            }

            Step();
        }

        Assert.Fail($"it never reached {typeof(TBehavior).Name}");
    }

    private void Kill()
    {
        _jawBat.Health = _player.DamageStrength;
        Swing();
        StepUntil<DeathBehavior>();
        Step(2 * FixedStepAccumulator.StepsPerSecond);
    }

    [Fact]
    public void ASwingHitsOnceAndTheBatFlashesBouncesAndRecovers()
    {
        var startY = _jawBat.Position.Y;

        Swing();

        Assert.Equal(expected: _jawBat.MaxHealth - _player.DamageStrength, actual: _jawBat.Health);
        Assert.True(_jawBat.Sprite.HurtFlashStepsLeft > 0);
        Assert.Equal(expected: EnemyAnimations.Hurt, actual: _jawBat.Sprite.Animation);
        Assert.True(_jawBat.Position.Y < startY);

        StepUntil<RecoverBehavior>();
        StepUntil<HoverBehavior>();
        Assert.Equal(expected: _jawBat.MaxHealth - _player.DamageStrength, actual: _jawBat.Health);
    }

    [Fact]
    public void AKilledBatFallsToTheFloorAndStaysDead()
    {
        Kill();
        Step(2 * FixedStepAccumulator.StepsPerSecond);

        Assert.IsType<DeathBehavior>(_jawBat.CurrentState?.Behavior);
        Assert.Equal(expected: EnemyAnimations.Dead, actual: _jawBat.Sprite.Animation);
        Assert.True(_jawBat.Sprite.Finished);
        Assert.Equal(expected: FloorTop, actual: _jawBat.BoxBottom);
    }

    [Fact]
    public void ADeadBatNeitherBitesNorIsHit()
    {
        Kill();
        _jawBat.Sprite.Animation = EnemyAnimations.Attack; // even with its jaws open on the player
        _jawBat.Sprite.Frame = JawBat.BiteHoldFrame;
        _jawBat.Sprite.Finished = true;
        _jawBat.BoxLeft = _player.BoxLeft;
        _jawBat.BoxTop = _player.BoxTop;

        _provider.GetRequiredService<ResolveAttacks>().Execute();
        TestSpriteSheets.PutInTheSwing(_jawBat, _player);
        Swing();

        Assert.Equal(expected: _vitals.MaxHealth, actual: _vitals.Health);
        Assert.Equal(expected: 0, actual: _jawBat.Sprite.HurtFlashStepsLeft);
    }

    [Fact]
    public void RestartingTheLevelBringsTheBatBack()
    {
        Kill();
        _map.EnemySpawns = [TestEnemyTypes.JawBatAt(x: 5, y: 5)];

        _provider.GetRequiredService<ResetActors>().Execute();
        _provider.GetRequiredService<SpawnActors>().Execute();
        var bat = Assert.Single(_provider.GetRequiredService<EnemyRoster>().JawBats);
        _player.Position.X += 3 * JawBatTuning.AggroRangeX;
        Step();

        Assert.Equal(expected: bat.MaxHealth, actual: bat.Health);
        Assert.IsType<HoverBehavior>(bat.CurrentState?.Behavior);
    }

    [Fact]
    public void FallingOntoTheBatStompsIt()
    {
        _player.BoxLeft = _jawBat.BoxLeft;
        _player.BoxTop = _jawBat.BoxTop - _player.Height - 2;
        _player.Collision.IsGrounded = false;

        for (var step = 0; step < 10 && _player.StompBounceDirection == 0; step++)
        {
            Step();
        }

        Assert.Equal(expected: _jawBat.MaxHealth - PlayerTuning.StompDamage, actual: _jawBat.Health);
        Assert.True(_player.Velocity.Y < 0);
    }
}
