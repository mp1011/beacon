namespace Beacon.Core.Tests.Integration;

/// <summary>A Scittertooth shooting a fireball at a player far away, and the fireball's flight, played out through the simulation.</summary>
public sealed class ScittertoothFireballTests : StepSimulationFixture
{
    private const int Width = 20;
    private const int Height = 28;
    private const int FrameSteps = SpriteSheet.DefaultFrameDuration;
    private const int Windup = 30;
    private const int OpenJawFrame = 3;
    private const int Min = 80;
    private const int Max = 160;
    private const int VeryLong = 100_000;

    private readonly Scittertooth _scittertooth;
    private readonly ActorSprite _playerSprite;
    private readonly PlayerVitals _vitals;
    private readonly EnemyRoster _roster;
    private readonly HashSet<Projectile> _shots = [];

    public ScittertoothFireballTests() : base(new Random(1))
    {
        _scittertooth = _provider.AddScittertooth();
        _playerSprite = _provider.GetRequiredService<ActorSprite>();
        _vitals = _provider.GetRequiredService<PlayerVitals>();
        _roster = _provider.GetRequiredService<EnemyRoster>();
        _provider.GetRequiredService<ParseKnockbackSettings>().Execute("""{ "speed": 1500, "steps": 20 }""");
        _playerSprite.Sheets = [TestSpriteSheets.Swinging()];
        _playerSprite.Animation = PlayerAnimations.Idle;

        // Left alone it stands for good, so it never walks off.
        _scittertooth.StandStepsMin = VeryLong;
        _scittertooth.StandStepsMax = VeryLong;
        _scittertooth.SightRangeX = 400;
        _scittertooth.SightRangeY = 48;
        _scittertooth.FireballDamage = 4;
        _scittertooth.FireballSpeed = 600;
        _scittertooth.FireballHeight = 15;
        _scittertooth.FireballMinDistance = Min;
        _scittertooth.FireballMaxDistance = Max;
        _scittertooth.FireballWindupSteps = Windup;
        _scittertooth.FireballCooldownSteps = 30;
        _scittertooth.FireballSheets = [FireballSheet()];
        _scittertooth.MaxStamina = 200;
        _scittertooth.Stamina = 200;
        _scittertooth.StaminaRecoveryPerSecond = 20;
        _scittertooth.StaminaCosts[EnemyActions.Fireball] = 100;
        UseSheet(weakspot: new PixelRect(X: 12, Y: 4, Width: 8, Height: 12));
        _scittertooth.BoxLeft = 2 * TileMap.TileSize;
        _scittertooth.BoxTop = FloorTop - Height;
        PlayerAt(distance: 120);
    }

    private void PlayerAt(int distance) => _player.BoxLeft = _scittertooth.BoxCentreX + distance - _player.Width / 2;

    private static SpriteSheet FireballSheet()
    {
        var flying = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 24, Height: 24),
            Hitbox: new PixelRect(X: 10, Y: 10, Width: 10, Height: 7),
            Origin: new PixelPoint(X: 18, Y: 14)
        );
        var impact = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 24, Width: 24, Height: 24),
            Hitbox: new PixelRect(X: 0, Y: 0, Width: 24, Height: 24),
            Origin: new PixelPoint(X: 16, Y: 10)
        );
        return new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
        {
            [ProjectileAnimations.Flying] = [[flying, flying]],
            [ProjectileAnimations.Impact] = [[impact, impact]],
        });
    }

    /// <summary>An attack whose jaws open on its fourth frame, the first with a damage hitbox, on the right of the art.</summary>
    private void UseSheet(PixelRect? weakspot)
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: Width, Height: Height),
            Hitbox: new PixelRect(X: 0, Y: 0, Width: Width, Height: Height),
            Origin: new PixelPoint(X: Width / 2, Y: Height)
        ) { WeakspotHitbox = weakspot };
        var open = frame with { DamageHitbox = new PixelRect(X: 12, Y: 8, Width: 10, Height: 10) };
        _scittertooth.Sprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
            {
                [EnemyAnimations.Idle] = [[frame]],
                [EnemyAnimations.Walk] = [[frame, frame]],
                [EnemyAnimations.Attack] = [[frame, frame, frame, open, open, frame]],
                [EnemyAnimations.Hurt] = [[frame, frame]],
                [EnemyAnimations.Dead] = [[frame, frame]],
            }),
        ];
        _scittertooth.Sprite.Animation = EnemyAnimations.Idle;
    }

    private int HealthLost => _vitals.MaxHealth - _vitals.Health;

    /// <summary>Steps, noting every fireball that exists after each.</summary>
    private void Watch(int count)
    {
        for (var i = 0; i < count; i++)
        {
            Step();
            _shots.UnionWith(_roster.Projectiles);
        }
    }

    /// <summary>One shot only: stamina for one, none recovered.</summary>
    private void OneShotOnly()
    {
        _scittertooth.MaxStamina = 100;
        _scittertooth.Stamina = 100;
        _scittertooth.StaminaRecoveryPerSecond = 0;
    }

    [Theory]
    [InlineData(Min)]
    [InlineData(120)]
    [InlineData(Max)]
    public void ItShootsAPlayerWithinRangeAndLevel(int distance)
    {
        PlayerAt(distance);

        Watch(120);

        Assert.NotEmpty(_shots);
    }

    [Theory]
    [InlineData(Min - 10)]
    [InlineData(0)]
    [InlineData(Max + 20)]
    public void ItDoesNotShootAPlayerCloserThanTheMinimumOrBeyondTheMaximum(int distance)
    {
        PlayerAt(distance);

        Watch(240);

        Assert.Empty(_shots);
    }

    [Fact]
    public void TheMaximumDoesNotGrowWithTheSightMultiplier()
    {
        _scittertooth.SightRangeX = 1_000;
        PlayerAt(Max + 40);

        Watch(240);

        Assert.Empty(_shots);
    }

    [Fact]
    public void ItDoesNotShootAPlayerBehindAWall()
    {
        var wallX = (_scittertooth.BoxCentreX + 60) / TileMap.TileSize;
        for (var y = 6; y < 10; y++)
        {
            Solid(x: wallX, y: y);
        }

        Watch(240);

        Assert.Empty(_shots);
    }

    [Fact]
    public void ItDoesNotShootAPlayerWellAboveIt()
    {
        var platformX = (_scittertooth.BoxCentreX + 120) / TileMap.TileSize;
        for (var x = platformX - 3; x <= platformX + 3; x++)
        {
            Solid(x: x, y: 7);
        }

        _player.BoxTop = 7 * TileMap.TileSize - _player.Height;

        Watch(240);

        Assert.Empty(_shots);
    }

    [Fact]
    public void WithAStaminaLimitBelowTheCostItNeverShoots()
    {
        _scittertooth.MaxStamina = 90;
        _scittertooth.Stamina = 90;

        Watch(600);

        Assert.Empty(_shots);
    }

    [Fact]
    public void WithAHigherLimitAndFasterRecoveryItShootsMoreOften()
    {
        _scittertooth.FireballDamage = 0;
        _scittertooth.FireballCooldownSteps = 0;
        _scittertooth.MaxStamina = 100;
        _scittertooth.Stamina = 100;
        _scittertooth.StaminaRecoveryPerSecond = 20;
        Watch(1800);
        var slow = _shots.Count;

        _shots.Clear();
        _scittertooth.StaminaRecoveryPerSecond = 60;
        _scittertooth.Stamina = 100;
        Watch(1800);
        var fast = _shots.Count;

        Assert.InRange(actual: slow, low: 1, high: fast - 1);
    }

    [Fact]
    public void ItFacesThePlayerAndStandsStillWhileShooting()
    {
        _player.BoxLeft = 0;
        _scittertooth.BoxLeft = 8 * TileMap.TileSize;
        PlayerAt(-120);
        var start = _scittertooth.Position.X;

        for (var i = 0; i < 300 && _shots.Count == 0; i++)
        {
            Watch(1);
            Assert.Equal(expected: start, actual: _scittertooth.Position.X);
        }

        Assert.True(_scittertooth.FacingLeft);
        var fireball = Assert.Single(_shots);
        Assert.True(fireball.FacingLeft);
        Assert.True(fireball.Velocity.X < 0);
    }

    [Fact]
    public void TheFireballLeavesOnTheOpenJawFrameAfterTheWindup()
    {
        OneShotOnly();
        var attackStart = -1;
        for (var step = 0; step < 300 && _shots.Count == 0; step++)
        {
            Step();
            if (attackStart < 0 && _scittertooth.Sprite.Animation == EnemyAnimations.Attack)
            {
                attackStart = step;
            }

            _shots.UnionWith(_roster.Projectiles);
            if (_shots.Count > 0)
            {
                Assert.Equal(expected: OpenJawFrame, actual: _scittertooth.Sprite.Frame);
                Assert.True(step - attackStart >= Windup + 3 * FrameSteps - FrameSteps);
            }
        }

        Assert.Single(_shots);
    }

    [Fact]
    public void TheFireballFliesHorizontallyAtAConstantSpeedAtItsHeight()
    {
        OneShotOnly();
        while (_roster.Projectiles.Count == 0)
        {
            Step();
        }

        var fireball = _roster.Projectiles[0];
        var height = fireball.Position.Y;
        Assert.Equal(expected: _scittertooth.BoxBottom - _scittertooth.FireballHeight, actual: height);
        Assert.Equal(expected: ProjectileAnimations.Flying, actual: fireball.Sprite.Animation);
        var x = fireball.Position.X;
        Step(10);

        Assert.Equal(expected: height, actual: fireball.Position.Y);
        Assert.InRange(actual: fireball.Position.X - x, low: 10, high: 40);
        Assert.False(fireball.FacingLeft);
    }

    [Fact]
    public void ItHurtsAPlayerInItsPathOnceAndExplodes()
    {
        OneShotOnly();
        _scittertooth.FireballHeight = 10;

        Watch(400);

        Assert.Equal(expected: _scittertooth.FireballDamage, actual: HealthLost);
        Assert.Empty(_roster.Projectiles);
        Assert.Single(_shots);
        Assert.True(_shots.Single().IsExploding);
        Assert.Equal(expected: ProjectileAnimations.Impact, actual: _shots.Single().Sprite.Animation);
    }

    [Fact]
    public void ItMissesAPlayerBelowItsPath()
    {
        OneShotOnly();
        _scittertooth.FireballHeight = _player.Height + 20;

        Watch(120);

        Assert.Equal(expected: 0, actual: HealthLost);
        Assert.False(_shots.Single().IsExploding);
    }

    [Fact]
    public void AFlashingPlayerLosesNoHealthButItStillExplodes()
    {
        OneShotOnly();
        _playerSprite.HurtFlashStepsLeft = VeryLong;

        Watch(400);

        Assert.Equal(expected: 0, actual: HealthLost);
        Assert.True(_shots.Single().IsExploding);
    }

    [Fact]
    public void ItsBiteHitboxHurtsNobodyDuringAShot()
    {
        OneShotOnly();
        _scittertooth.FireballMinDistance = 0;
        _scittertooth.BiteDistance = 0;
        _scittertooth.BiteDamage = 5;
        _scittertooth.FireballDamage = 0;
        _player.BoxLeft = _scittertooth.BoxRight;

        Watch(300);

        Assert.NotEmpty(_shots);
        Assert.Equal(expected: 0, actual: HealthLost);
    }

    [Fact]
    public void AHitOnTheWeakSpotDuringTheWindupCancelsTheShot()
    {
        OneShotOnly();
        _scittertooth.FireballMinDistance = 0;
        _scittertooth.BiteDistance = 0;
        _scittertooth.FireballWindupSteps = 200;
        _player.BoxLeft = _scittertooth.BoxLeft - _player.Width;
        while (_scittertooth.Sprite.Animation != EnemyAnimations.Attack)
        {
            Step();
        }

        _input.AttackPressed = true;
        Watch(3);
        Watch(400);

        Assert.Empty(_shots);
        Assert.Equal(expected: _scittertooth.MaxHealth - _player.DamageStrength, actual: _scittertooth.Health);
    }

    [Fact]
    public void ItPassesAnotherEnemyWithoutEffect()
    {
        var orc = _provider.AddOrc();
        orc.BoxLeft = _scittertooth.BoxRight + 40;
        orc.BoxTop = FloorTop - orc.Height;
        var fireball = Shoot();
        var health = orc.Health;

        Step(40);

        Assert.True(fireball.Position.X > orc.BoxRight);
        Assert.False(fireball.IsExploding);
        Assert.Equal(expected: health, actual: orc.Health);
    }

    [Fact]
    public void ItExplodesFlushAgainstAWall()
    {
        for (var y = 8; y < 10; y++)
        {
            Solid(x: 10, y: y);
        }

        var fireball = Shoot();

        Step(200);

        Assert.True(fireball.IsExploding);

        // Its flying hitbox ends 2 px past its origin.
        Assert.Equal(expected: 10 * TileMap.TileSize - 2, actual: fireball.Position.X);
        Assert.Equal(expected: 0, actual: HealthLost);
    }

    [Fact]
    public void AnExplosionPlaysOnceThenDisappears()
    {
        for (var y = 8; y < 10; y++)
        {
            Solid(x: 10, y: y);
        }

        Shoot();

        Step(300);

        Assert.Empty(_roster.Projectiles);
    }

    [Fact]
    public void ARestartedLevelHasNoFireballs()
    {
        Shoot();
        Assert.NotEmpty(_roster.Projectiles);

        _provider.GetRequiredService<ResetActors>().Execute();

        Assert.Empty(_roster.Projectiles);
    }

    [Fact]
    public void AFireballThatLeavesTheLoadedTilesIsRemoved()
    {
        var fireball = Shoot();
        fireball.Position.X = (LightMap.FalloffRadius + 80) * TileMap.TileSize - 2;

        Step(20);

        Assert.Empty(_roster.Projectiles);
    }

    /// <summary>A fireball flying right from the Scittertooth's mouth, with it standing idle and the player out of its range.</summary>
    private Projectile Shoot()
    {
        PlayerAt(0);
        _player.BoxLeft = 0;
        _scittertooth.Sprite.Animation = EnemyAnimations.Attack;
        _scittertooth.Sprite.Frame = OpenJawFrame;
        _provider.GetRequiredService<ShootFireball>().Execute(_scittertooth);
        return _roster.Projectiles[^1];
    }
}
