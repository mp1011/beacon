namespace Beacon.Core.Tests.Integration;

/// <summary>A Scittertooth biting a player who stands touching it, played out through the simulation.</summary>
public sealed class ScittertoothBiteTests : StepSimulationFixture
{
    private const int Width = 20;
    private const int Height = 28;
    private const int FrameSteps = SpriteSheet.DefaultFrameDuration;
    private const int BiteFrames = 5;
    private const int BiteSteps = BiteFrames * FrameSteps;
    private const int VeryLong = 100_000;

    private readonly Scittertooth _scittertooth;
    private readonly ActorSprite _playerSprite;
    private readonly PlayerVitals _vitals;

    public ScittertoothBiteTests() : base(new Random(1))
    {
        _scittertooth = _provider.AddScittertooth();
        _playerSprite = _provider.GetRequiredService<ActorSprite>();
        _vitals = _provider.GetRequiredService<PlayerVitals>();
        _provider.GetRequiredService<ParseKnockbackSettings>().Execute("""{ "speed": 1500, "steps": 20 }""");
        _playerSprite.Sheets = [TestSpriteSheets.Swinging()];
        _playerSprite.Animation = PlayerAnimations.Idle;

        // Left alone it stands for good, so it never walks off.
        _scittertooth.StandStepsMin = VeryLong;
        _scittertooth.StandStepsMax = VeryLong;
        _scittertooth.BiteCooldownSteps = 30;
        _scittertooth.BiteDamage = 5;
        _scittertooth.MaxStamina = 200;
        _scittertooth.Stamina = 200;
        _scittertooth.StaminaRecoveryPerSecond = 20;
        _scittertooth.StaminaCosts[EnemyActions.Attack] = 30;
        UseSheet(weakspot: new PixelRect(X: 12, Y: 4, Width: 8, Height: 12));
        _scittertooth.BoxLeft = 100;
        _scittertooth.BoxTop = FloorTop - Height;
        PlayerOnItsLeft();
    }

    private void PlayerOnItsLeft() => _player.BoxLeft = _scittertooth.BoxLeft - _player.Width;

    private void PlayerOnItsRight() => _player.BoxLeft = _scittertooth.BoxRight;

    /// <summary>A bite whose jaws, on the right of the art, close on its third frame and reach 2 px past its body.</summary>
    private void UseSheet(PixelRect? weakspot)
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: Width, Height: Height),
            Hitbox: new PixelRect(X: 0, Y: 0, Width: Width, Height: Height),
            Origin: new PixelPoint(X: Width / 2, Y: Height)
        ) { WeakspotHitbox = weakspot };
        var bite = frame with { DamageHitbox = new PixelRect(X: 12, Y: 8, Width: 10, Height: 10) };
        _scittertooth.Sprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
            {
                [EnemyAnimations.Idle] = [[frame]],
                [EnemyAnimations.Walk] = [[frame, frame]],
                [EnemyAnimations.Attack] = [[frame, frame, bite, bite, frame]],
                [EnemyAnimations.Hurt] = [[frame, frame]],
                [EnemyAnimations.Dead] = [[frame, frame]],
            }),
        ];
        _scittertooth.Sprite.Animation = EnemyAnimations.Idle;
    }

    private int HealthLost => _vitals.MaxHealth - _vitals.Health;

    private bool Biting => _scittertooth.Sprite.Animation == EnemyAnimations.Attack;

    /// <summary>Steps until it is biting; false if it never does.</summary>
    private bool StepUntilBiting()
    {
        for (var i = 0; i < 300; i++)
        {
            if (Biting)
            {
                return true;
            }

            Step();
        }

        return false;
    }

    [Fact]
    public void ABiteHurtsAPlayerTouchingItExactlyOnce()
    {
        _scittertooth.BiteCooldownSteps = VeryLong;

        Step(BiteSteps + 100);

        Assert.Equal(expected: _scittertooth.BiteDamage, actual: HealthLost);
    }

    [Fact]
    public void ItBitesAPlayerOnEitherSide()
    {
        PlayerOnItsRight();
        _scittertooth.BiteCooldownSteps = VeryLong;

        Step(BiteSteps + 100);

        Assert.Equal(expected: _scittertooth.BiteDamage, actual: HealthLost);
    }

    [Fact]
    public void ItFacesThePlayerToBiteThem()
    {
        PlayerOnItsRight();
        Assert.True(StepUntilBiting());
        Assert.False(_scittertooth.FacingLeft);

        _player.BoxLeft = 0;
        PlayerOnItsLeft();
        _scittertooth.BiteCooldownSteps = 0;
        Step(BiteSteps + 100);

        Assert.Equal(expected: EnemyAnimations.Attack, actual: _scittertooth.Sprite.Animation);
        Assert.True(_scittertooth.FacingLeft);
    }

    [Fact]
    public void ItDoesNotBiteAPlayerOutOfRange()
    {
        _player.BoxLeft = 0;

        Step(300);

        Assert.Equal(expected: 0, actual: HealthLost);
        Assert.False(Biting);
    }

    [Fact]
    public void ItBitesAPlayerTooCloseToBeInSightWithoutChasingThem()
    {
        _scittertooth.SightRangeX = 1;
        _scittertooth.SightRangeY = 1;
        _scittertooth.BiteCooldownSteps = VeryLong;
        var start = _scittertooth.Position.X;

        Step(BiteSteps + 100);

        Assert.Equal(expected: _scittertooth.BiteDamage, actual: HealthLost);
        Assert.Equal(expected: start, actual: _scittertooth.Position.X);
    }

    [Fact]
    public void ABiteIsFollowedByACooldownBeforeTheNext()
    {
        var starts = new List<int>();
        var wasBiting = false;
        for (var step = 0; step < 400; step++)
        {
            Step();
            if (Biting && !wasBiting)
            {
                starts.Add(step);
            }

            wasBiting = Biting;
        }

        Assert.True(starts.Count >= 2);
        Assert.True(starts[1] - starts[0] >= BiteSteps + _scittertooth.BiteCooldownSteps);
    }

    [Fact]
    public void AFlashingPlayerIsNotBitten()
    {
        _scittertooth.BiteCooldownSteps = VeryLong;
        _playerSprite.HurtFlashStepsLeft = 10 * BiteSteps;

        Step(BiteSteps + 20);

        Assert.Equal(expected: 0, actual: HealthLost);
    }

    [Fact]
    public void WithAStaminaLimitBelowTheCostItNeverBites()
    {
        _scittertooth.MaxStamina = 20;
        _scittertooth.Stamina = 20;

        Step(600);

        Assert.Equal(expected: 0, actual: HealthLost);
        Assert.False(Biting);
    }

    [Fact]
    public void ABiteSpendsItsStamina()
    {
        Assert.True(StepUntilBiting());

        Assert.True(_scittertooth.Stamina <= 200 - 30 + 1);
    }

    [Fact]
    public void ItsPositionDoesNotChangeBetweenTheStartAndEndOfABiteBegunAtRest()
    {
        Step();
        Assert.True(StepUntilBiting());
        var start = _scittertooth.Position.X;

        while (Biting)
        {
            Step();
            Assert.Equal(expected: start, actual: _scittertooth.Position.X);
        }
    }

    [Fact]
    public void ABiteBegunWhileSlidingStopsItAtOnce()
    {
        _scittertooth.Velocity.X = 400;
        Step();
        Assert.True(StepUntilBiting());
        var start = _scittertooth.Position.X;

        Step(FrameSteps);

        Assert.Equal(expected: start, actual: _scittertooth.Position.X);
    }

    [Fact]
    public void AHitOnTheWeakSpotBeforeTheJawsCloseRecoilsItAndTheBiteDealsNoDamage()
    {
        _scittertooth.BiteCooldownSteps = VeryLong;
        Assert.True(StepUntilBiting());

        _input.AttackPressed = true;
        Step(3);
        Step(BiteSteps + 100);

        Assert.Equal(expected: 0, actual: HealthLost);
        Assert.Equal(expected: _scittertooth.MaxHealth - _player.DamageStrength, actual: _scittertooth.Health);
    }
}
