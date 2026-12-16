namespace Beacon.Core.Tests.Commands.Level;

public class RespawnDeadEnemiesTests
{
    private const int MaxHealth = 30;
    private const int Far = 100 * Camera.ViewWidth;

    private readonly Camera _camera = new();

    /// <summary>One band over every tile.</summary>
    private static DarkLevelBands Band(int respawnHpLimit, int staminaLimit = 100) => new()
    {
        Bands = [new(UpToDistance: null, StaminaLimit: staminaLimit, RespawnHpLimit: respawnHpLimit)],
    };

    private static Orc DeadOrc(int x = 0, int y = 0) => new()
    {
        MaxHealth = MaxHealth,
        Health = 0,
        MaxStamina = 50,
        Position = { X = x, Y = y },
        Collision = { IsGrounded = true },
    };

    private void Respawn(EnemyRoster roster, DarkLevelBands? bands = null)
    {
        var findBand = new FindEnemyDarkBand(TestDarkLevels.Finder(bands ?? Band(MaxHealth + 1)));
        var regulate = new RegulateEnemyStamina(findBand);
        new RespawnDeadEnemies(roster, camera: _camera, findEnemyDarkBand: findBand, regulateEnemyStamina: regulate)
            .Execute();
    }

    private void Respawn(Orc orc, DarkLevelBands? bands = null) => Respawn(TestRosters.Of(orc), bands);

    private void LookFarAway() => _camera.Position.X = Far;

    [Fact]
    public void AnOrcStaysDeadWhileTheCameraIsOverIt()
    {
        var orc = DeadOrc(x: 100, y: 100);

        Respawn(orc);

        Assert.Equal(expected: 0, actual: orc.Health);
    }

    [Fact]
    public void AnOrcComesBackWhereItDiedInItsStartState()
    {
        var orc = DeadOrc(x: 100, y: 90);
        orc.CurrentState = new EnemyBehaviorState<Orc>(new DeathBehavior());
        orc.FacingLeft = true;
        orc.PendingKnockbackDirection = 1;
        orc.KnockbackStepsLeft = 3;
        orc.AttackCooldownStepsLeft = 4;
        orc.AttackHitRegistered = true;
        orc.Velocity.X = 12;
        orc.Sprite.Animation = EnemyAnimations.Dead;
        orc.Sprite.Frame = 2;
        orc.Sprite.Loops = false;
        orc.Sprite.Finished = true;
        orc.Sprite.HurtFlashStepsLeft = 5;
        LookFarAway();

        Respawn(orc);

        Assert.Equal(
            expected: (MaxHealth, 50, 100, 90),
            actual: (orc.Health, orc.Stamina, orc.Position.X, orc.Position.Y)
        );
        Assert.Null(orc.CurrentState);
        Assert.Equal(
            expected: (false, 0, 0, 0, false, 0),
            actual: (orc.FacingLeft, orc.PendingKnockbackDirection, orc.KnockbackStepsLeft,
                orc.AttackCooldownStepsLeft, orc.AttackHitRegistered, orc.Velocity.X)
        );
        Assert.Equal(
            expected: (EnemyAnimations.Idle, 0, true, false, 0),
            actual: (orc.Sprite.Animation, orc.Sprite.Frame, orc.Sprite.Loops, orc.Sprite.Finished,
                orc.Sprite.HurtFlashStepsLeft)
        );
    }

    [Fact]
    public void ItsStaminaIsFullOnlyUpToItsBandsLimit()
    {
        var orc = DeadOrc();
        LookFarAway();

        Respawn(orc, bands: Band(respawnHpLimit: MaxHealth + 1, staminaLimit: 20));

        Assert.Equal(expected: 20, actual: orc.Stamina);
    }

    [Theory]
    [InlineData(MaxHealth)]
    [InlineData(MaxHealth - 1)]
    [InlineData(0)]
    public void AnEnemyNotBelowTheLimitStaysDead(int limit)
    {
        var orc = DeadOrc();
        LookFarAway();

        Respawn(orc, bands: Band(limit));

        Assert.Equal(expected: 0, actual: orc.Health);
    }

    /// <summary>The band that counts is the one where it lies, not where the camera is.</summary>
    [Theory]
    [InlineData(0, false)]
    [InlineData(2 * TestDarkLevels.BandWidth, true)]
    public void TheBandIsThatOfTheDeathTile(int tile, bool respawns)
    {
        var bands = new DarkLevelBands
        {
            Bands =
            [
                new(UpToDistance: TestDarkLevels.BandWidth, StaminaLimit: 0),
                new(UpToDistance: null, StaminaLimit: 0, RespawnHpLimit: MaxHealth + 1),
            ],
        };
        var orc = DeadOrc(x: tile * TileMap.TileSize, y: 2 * TileMap.TileSize);
        LookFarAway();

        Respawn(orc, bands: bands);

        Assert.Equal(expected: respawns, actual: !orc.IsDead());
    }

    [Theory]
    [InlineData(2 * Camera.ViewWidth - 1, 0, false)]
    [InlineData(2 * Camera.ViewWidth, 0, true)]
    [InlineData(-Camera.ViewWidth, 0, false)]
    [InlineData(-Camera.ViewWidth - 1, 0, true)]
    [InlineData(0, 2 * Camera.ViewHeight - 1, false)]
    [InlineData(0, 2 * Camera.ViewHeight, true)]
    [InlineData(0, -Camera.ViewHeight, false)]
    [InlineData(0, -Camera.ViewHeight - 1, true)]
    public void TheDeathSpotMustBeMoreThanAViewOutsideTheCamera(int x, int y, bool respawns)
    {
        var orc = DeadOrc(x, y);

        Respawn(orc);

        Assert.Equal(expected: respawns, actual: !orc.IsDead());
    }

    [Fact]
    public void AnEnemyStillFallingIsNotYetBroughtBack()
    {
        var orc = DeadOrc();
        orc.Collision.IsGrounded = false;
        LookFarAway();

        Respawn(orc);

        Assert.Equal(expected: 0, actual: orc.Health);
    }

    [Fact]
    public void ALivingEnemyIsLeftAlone()
    {
        var orc = DeadOrc();
        orc.Health = 1;
        orc.FacingLeft = true;
        LookFarAway();

        Respawn(orc);

        Assert.Equal(expected: (1, true), actual: (orc.Health, orc.FacingLeft));
    }

    [Fact]
    public void AJawBatTakesOffAndMakesItsHomeAboveWhereItDied()
    {
        var jawBat = new JawBat
        {
            MaxHealth = MaxHealth,
            Health = 0,
            MaxStamina = 40,
            Position = { X = 100, Y = 90 },
            Collision = { IsGrounded = true },
            HomePosition = new PixelPoint(X: 500, Y: 20),
            HasFlapped = true,
        };
        LookFarAway();

        Respawn(TestRosters.OfJawBats(jawBat));

        var home = new PixelPoint(X: 100, Y: 90 - jawBat.RecoverHeight);
        Assert.Equal(
            expected: (MaxHealth, 40, 100, 90),
            actual: (jawBat.Health, jawBat.Stamina, jawBat.Position.X, jawBat.Position.Y)
        );
        Assert.Equal(expected: (home, home), actual: (jawBat.HomePosition, jawBat.TargetPosition));
        Assert.Equal(
            expected: (-jawBat.FlapBoost, false, false, EnemyAnimations.Flying),
            actual: (jawBat.Velocity.Y, jawBat.Collision.IsGrounded, jawBat.HasFlapped, jawBat.Sprite.Animation)
        );
    }
}
