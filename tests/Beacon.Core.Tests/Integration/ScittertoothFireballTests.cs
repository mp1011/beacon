namespace Beacon.Core.Tests.Integration;

/// <summary>A Scittertooth's shot and the fireball's flight, played out through the simulation.</summary>
public sealed class ScittertoothFireballTests : ScittertoothFireballFixture
{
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

    [Theory]
    [InlineData(8)]
    [InlineData(2)]
    public void TheFireballFliesHorizontallyAtAConstantSpeedFromTheMiddleOfItsJaws(int jawTop)
    {
        UseSheet(weakspot: null, jawTop);
        OneShotOnly();
        WatchUntilItShoots();

        var fireball = _roster.Projectiles[0];
        var height = fireball.Position.Y;
        Assert.Equal(expected: _scittertooth.BoxTop + jawTop + JawHeight / 2, actual: height);
        Assert.Equal(expected: ProjectileAnimations.Flying, actual: fireball.Sprite.Animation);
        var x = fireball.Position.X;
        Step(10);

        Assert.Equal(expected: height, actual: fireball.Position.Y);
        Assert.InRange(actual: fireball.Position.X - x, low: 10, high: 40);
        Assert.False(fireball.FacingLeft);
    }

    [Fact]
    public void TheFireballLeavesThatFarAboveTheMiddleOfItsJaws()
    {
        _scittertooth.FireballRise = 6;
        WatchUntilItShoots();

        Assert.Equal(expected: _scittertooth.BoxTop + 8 + JawHeight / 2 - 6, actual: _shots.First().Position.Y);
    }

    [Fact]
    public void ItHurtsAPlayerInItsPathOnceAndExplodes()
    {
        OneShotOnly();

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
        UseSheet(weakspot: null, jawTop: -_player.Height);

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

    [Theory]
    [InlineData(TileType.SlantFloor, true)]
    [InlineData(TileType.SlantFloorPlatform, false)]
    public void TheFireballExplodesOnASlantedFloorButPassesASlantedPlatform(TileType type, bool explodes)
    {
        OneShotOnly();
        WatchUntilItShoots();
        var fireball = _roster.Projectiles[0];
        var column = TileMap.TileAt(fireball.BoxRight) + 1;
        _map.SetSlant(x: column, y: TileMap.TileAt(fireball.BoxCentreY), type, left: 1, right: 0);

        while (!fireball.IsExploding && fireball.BoxLeft < column * TileMap.TileSize)
        {
            Step();
        }

        Assert.Equal(expected: explodes, actual: fireball.IsExploding);
    }
}
