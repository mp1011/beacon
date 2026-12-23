namespace Beacon.Core.Tests.Integration;

/// <summary>A Scittertooth standing on the floor with the stamina for two fireballs, and a player within its range.</summary>
public abstract class ScittertoothFireballFixture : StepSimulationFixture
{
    protected const int Width = 20;
    protected const int Height = 28;
    protected const int FrameSteps = SpriteSheet.DefaultFrameDuration;
    protected const int Windup = 30;
    protected const int OpenJawFrame = 3;
    protected const int JawHeight = 10;
    protected const int Min = 80;
    protected const int Max = 160;
    protected const int VeryLong = 100_000;

    protected readonly Scittertooth _scittertooth;
    protected readonly ActorSprite _playerSprite;
    protected readonly PlayerVitals _vitals;
    protected readonly EnemyRoster _roster;
    protected readonly HashSet<Projectile> _shots = [];

    protected ScittertoothFireballFixture() : base(new Random(1))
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
        _scittertooth.BiteLungeSpeed = 512; // for bites only: no shot may move it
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

    protected void PlayerAt(int distance) => _player.BoxLeft = _scittertooth.BoxCentreX + distance - _player.Width / 2;

    protected static SpriteSheet FireballSheet()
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
    protected void UseSheet(PixelRect? weakspot, int jawTop = 8)
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: Width, Height: Height),
            Hitbox: new PixelRect(X: 0, Y: 0, Width: Width, Height: Height),
            Origin: new PixelPoint(X: Width / 2, Y: Height)
        ) { WeakspotHitbox = weakspot };
        var open = frame with { DamageHitbox = new PixelRect(X: 12, Y: jawTop, Width: 10, Height: JawHeight) };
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

    protected int HealthLost => _vitals.MaxHealth - _vitals.Health;

    /// <summary>Steps, noting every fireball that exists after each.</summary>
    protected void Watch(int count)
    {
        for (var i = 0; i < count; i++)
        {
            Step();
            _shots.UnionWith(_roster.Projectiles);
        }
    }

    protected void WatchUntilItShoots()
    {
        for (var i = 0; i < 300 && _shots.Count == 0; i++)
        {
            Watch(1);
        }

        Assert.NotEmpty(_shots);
    }

    /// <summary>One shot only: stamina for one, none recovered.</summary>
    protected void OneShotOnly()
    {
        _scittertooth.MaxStamina = 100;
        _scittertooth.Stamina = 100;
        _scittertooth.StaminaRecoveryPerSecond = 0;
    }
}
