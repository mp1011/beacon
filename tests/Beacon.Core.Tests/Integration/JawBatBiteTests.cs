namespace Beacon.Core.Tests.Integration;

/// <summary>A whole bite played out through the simulation, against a player standing on the floor.</summary>
public sealed class JawBatBiteTests : StepSimulationFixture
{
    private readonly JawBat _jawBat;
    private readonly PlayerVitals _vitals;
    private readonly ActorSprite _playerSprite;

    public JawBatBiteTests()
    {
        _jawBat = _provider.AddJawBat();
        _vitals = _provider.GetRequiredService<PlayerVitals>();
        _playerSprite = _provider.GetRequiredService<ActorSprite>();
        _jawBat.Sprite.Sheets = [TestSpriteSheets.FlyingAndBiting()];
        _jawBat.Sprite.Animation = EnemyAnimations.Flying;

        // The orc stays out of it.
        var orc = _provider.AddOrc();
        orc.Health = 0;
        orc.BoxLeft = 280;
        orc.BoxTop = FloorTop - orc.Height;
        _player.BoxLeft = 100;
    }

    [Theory]
    [InlineData(1, 24)]
    [InlineData(-1, 24)]
    [InlineData(1, 0)]
    [InlineData(1, 36)]
    public void ABiteFromAboveHurtsAStandingPlayerOnce(int side, int pixelsBeside)
    {
        BatStarts(side * pixelsBeside);

        PlayOutOneBite();

        Assert.Equal(expected: _vitals.MaxHealth - _jawBat.BiteDamage, actual: _vitals.Health);
    }

    [Fact]
    public void AStillFlashingPlayerTakesNoBiteDamage()
    {
        BatStarts(pixelsRight: 24);
        _playerSprite.HurtFlashStepsLeft = 10 * FixedStepAccumulator.StepsPerSecond;

        PlayOutOneBite();

        Assert.Equal(expected: _vitals.MaxHealth, actual: _vitals.Health);
    }

    [Fact]
    public void ADodgedBiteBumpsOffTheFloorAndClimbsBackUp()
    {
        _jawBat.Sprite.Sheets =
        [
            TestSpriteSheets.FlyingAndBiting(),
            TestSpriteSheets.Of(EnemyAnimations.Hurt, TestSpriteSheets.OrcFrame, TestSpriteSheets.OrcFrame),
        ];
        BatStarts(pixelsRight: 24);
        StepUntil<JawBatBiteBehavior>();
        _player.Position.X += 3 * JawBatTuning.AggroRangeX; // dodged: far enough to be forgotten

        StepUntil<BumpBehavior>();

        Assert.Equal(expected: _jawBat.MaxHealth, actual: _jawBat.Health);
        Assert.True(condition: _jawBat.Velocity.Y < 0, userMessage: "it is not bouncing");

        StepUntil<RecoverBehavior>();
        var target = _jawBat.TargetPosition;
        Assert.Equal(expected: FloorTop - JawBatTuning.RecoverHeight, actual: target.Y);

        StepUntil<HoverBehavior>();

        var slack = TileMap.TileSize / 2;
        Assert.InRange(actual: _jawBat.Position.Y, low: target.Y - slack, high: target.Y + slack);
    }

    [Fact]
    public void APlayerWhoStepsAsideIsMissedAndItKeepsBitingUntilTheGround()
    {
        BatStarts(pixelsRight: 24);
        StepUntil<JawBatBiteBehavior>();
        _player.Position.X -= 3 * TileMap.TileSize; // still well within its sight

        var highest = _jawBat.Position.Y;
        var start = highest;
        while (_jawBat.CurrentState?.Behavior is JawBatBiteBehavior)
        {
            Assert.Equal(expected: EnemyAnimations.Attack, actual: _jawBat.Sprite.Animation);
            Assert.True(_jawBat.Sprite.Frame <= JawBat.BiteHoldFrame);
            highest = Math.Min(highest, _jawBat.Position.Y);
            Step();
        }

        Assert.IsType<BumpBehavior>(_jawBat.CurrentState?.Behavior);
        Assert.True(condition: highest < start, userMessage: "it did not thrust upward first");
        Assert.Equal(expected: _vitals.MaxHealth, actual: _vitals.Health);
        Assert.Equal(expected: _jawBat.MaxHealth, actual: _jawBat.Health);
    }

    private void StepUntil<TBehavior>()
    {
        for (var step = 0; step < 3 * FixedStepAccumulator.StepsPerSecond; step++)
        {
            Step();
            if (_jawBat.CurrentState?.Behavior is TBehavior)
            {
                return;
            }
        }

        Assert.Fail($"it never reached {typeof(TBehavior).Name}");
    }

    private void BatStarts(int pixelsRight)
    {
        _jawBat.Position.X = _player.Position.X + pixelsRight;
        _jawBat.Position.Y = _player.Position.Y - JawBatTuning.HeightAbovePlayer;
        _jawBat.SettleHere();
    }

    /// <summary>Steps until the JawBat has started a bite and ended it.</summary>
    private void PlayOutOneBite()
    {
        var bitten = false;
        for (var step = 0; step < 3 * FixedStepAccumulator.StepsPerSecond; step++)
        {
            Step();
            var biting = _jawBat.CurrentState?.Behavior is JawBatBiteBehavior;
            if (bitten && !biting)
            {
                return;
            }

            bitten |= biting;
        }

        Assert.Fail(bitten ? "the bite never ended" : "it never bit");
    }
}
