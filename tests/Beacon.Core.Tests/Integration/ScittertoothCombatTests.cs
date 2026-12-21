namespace Beacon.Core.Tests.Integration;

/// <summary>The player fighting a Scittertooth that stands still, played out through the simulation.</summary>
public sealed class ScittertoothCombatTests : StepSimulationFixture
{
    private const int Width = 20;
    private const int Height = 28;

    // The art faces right, and it turns to face the player on its left, so a head at the art's right end is near the weapon.
    private static readonly PixelRect HeadTowardsThePlayer = new(X: 12, Y: 4, Width: 8, Height: 12);

    private readonly Scittertooth _scittertooth;

    public ScittertoothCombatTests()
    {
        _scittertooth = _provider.AddScittertooth();
        _provider.GetRequiredService<ParseKnockbackSettings>().Execute("""{ "speed": 1500, "steps": 20 }""");
        var playerSprite = _provider.GetRequiredService<ActorSprite>();
        playerSprite.Sheets = [TestSpriteSheets.Swinging()];
        playerSprite.Animation = PlayerAnimations.Idle;
        UseWeakspot(HeadTowardsThePlayer);
        _scittertooth.BoxLeft = 55;
        _scittertooth.BoxTop = FloorTop - Height;
        Step(); // settle on the floor
    }

    /// <summary>Gives it a sheet whose frames have this weak spot, in a frame {Width} wide and {Height} high.</summary>
    private void UseWeakspot(PixelRect? weakspot)
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: Width, Height: Height),
            Hitbox: new PixelRect(X: 0, Y: 0, Width: Width, Height: Height),
            Origin: new PixelPoint(X: Width / 2, Y: Height)
        ) { WeakspotHitbox = weakspot };
        _scittertooth.Sprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
            {
                [EnemyAnimations.Idle] = [[frame]],
                [EnemyAnimations.Hurt] = [[frame, frame]],
                [EnemyAnimations.Dead] = [[frame, frame]],
            }),
        ];
        _scittertooth.Sprite.Animation = EnemyAnimations.Idle;
    }

    private void Swing()
    {
        _input.AttackPressed = true;
        Step(3);
    }

    [Fact]
    public void AHitOnTheWeakSpotHurtsItAndRecoilsItAwayFromThePlayer()
    {
        var startX = _scittertooth.Position.X;

        Swing();

        Assert.Equal(expected: _scittertooth.MaxHealth - _player.DamageStrength, actual: _scittertooth.Health);
        Assert.Equal(expected: EnemyAnimations.Hurt, actual: _scittertooth.Sprite.Animation);
        Assert.True(_scittertooth.Position.X > startX);
    }

    [Fact]
    public void AHitElsewhereHurtsItAndFlashesButLeavesItWhereItStands()
    {
        UseWeakspot(new PixelRect(X: 0, Y: 4, Width: 6, Height: 12)); // at its tail, out of the weapon's reach
        var startX = _scittertooth.Position.X;

        Swing();
        Step(20);

        Assert.Equal(expected: _scittertooth.MaxHealth - _player.DamageStrength, actual: _scittertooth.Health);
        Assert.Equal(expected: EnemyAnimations.Idle, actual: _scittertooth.Sprite.Animation);
        Assert.Equal(expected: startX, actual: _scittertooth.Position.X);
    }

    [Fact]
    public void AHitWhileAFrameHasNoWeakSpotNeverRecoils()
    {
        UseWeakspot(null);
        var startX = _scittertooth.Position.X;

        Swing();
        Step(20);

        Assert.Equal(
            expected: (EnemyAnimations.Idle, startX),
            actual: (_scittertooth.Sprite.Animation, _scittertooth.Position.X)
        );
    }

    [Fact]
    public void RecoiledBesideALedgeItFallsBelowThePlatform()
    {
        _scittertooth.BoxLeft = 20 * TileMap.TileSize - Width - 1; // on the last tile of the floor
        _player.BoxLeft = _scittertooth.BoxLeft - 16;
        Step();

        Swing();
        Step(40);

        Assert.True(_scittertooth.BoxTop > FloorTop);
    }

    [Fact]
    public void ItsBodyIsSolidToThePlayer()
    {
        _player.BoxLeft = 20;
        Step();
        _input.RightHeld = true;

        Step(60);

        Assert.True(_player.BoxRight <= _scittertooth.BoxLeft);
    }

    [Fact]
    public void APlayerFallingOnItBouncesAndDamagesItWithoutRecoil()
    {
        var startX = _scittertooth.Position.X;
        _player.BoxLeft = _scittertooth.BoxLeft + 2;
        _player.BoxTop = _scittertooth.BoxTop - _player.Height - 8;

        for (var step = 0; step < 60 && _scittertooth.Health == _scittertooth.MaxHealth; step++)
        {
            Step();
        }

        Assert.Equal(expected: _scittertooth.MaxHealth - _player.StompDamage, actual: _scittertooth.Health);
        Assert.NotEqual(expected: 0, actual: _player.StompBounceDirection);
        Assert.Equal(
            expected: (EnemyAnimations.Idle, startX),
            actual: (_scittertooth.Sprite.Animation, _scittertooth.Position.X)
        );
    }

    [Fact]
    public void WithNoHealthLeftItPlaysDeadStaysDownAndTakesNoMoreHits()
    {
        _scittertooth.Health = 0;
        Step(3);
        Assert.Equal(expected: EnemyAnimations.Dead, actual: _scittertooth.Sprite.Animation);

        Swing();
        Step(60);

        Assert.Equal(expected: EnemyAnimations.Dead, actual: _scittertooth.Sprite.Animation);
        Assert.Equal(
            expected: (0, 0),
            actual: (_scittertooth.PendingKnockbackDirection, _scittertooth.Sprite.HurtFlashStepsLeft)
        );
    }

    [Fact]
    public void ADeadOneDoesNotBlockThePlayer()
    {
        _scittertooth.Health = 0;
        _player.BoxLeft = 20;
        Step(3);
        _input.RightHeld = true;

        Step(60);

        Assert.True(_player.BoxRight > _scittertooth.BoxLeft);
    }
}
