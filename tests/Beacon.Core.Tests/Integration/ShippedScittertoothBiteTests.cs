namespace Beacon.Core.Tests.Integration;

/// <summary>
/// Whether the shipped Scittertooth sheet's bite can reach a player pushing against it. Only that it reaches, never how
/// far or how hard, since those are free to change.
/// </summary>
public sealed class ShippedScittertoothBiteTests : StepSimulationFixture
{
    private const int VeryLong = 100_000;

    private readonly Scittertooth _scittertooth;
    private readonly PlayerVitals _vitals;

    public ShippedScittertoothBiteTests() : base(new Random(1))
    {
        _vitals = _provider.GetRequiredService<PlayerVitals>();
        _scittertooth = _provider.AddScittertooth();
        _scittertooth.Sprite.Sheets =
        [
            new ParseSpriteSheet().Execute(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "scittertooth.pixels.json"))),
        ];
        _scittertooth.Sprite.Animation = EnemyAnimations.Idle;
        _scittertooth.StandStepsMin = VeryLong;
        _scittertooth.StandStepsMax = VeryLong;
        _scittertooth.BiteCooldownSteps = VeryLong;
        _scittertooth.BoxLeft = 100;
        _scittertooth.BoxTop = FloorTop - _scittertooth.Height;
        Step();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ItsBiteReachesAPlayerPushingIntoItFromEitherSide(bool playerOnTheRight)
    {
        _player.BoxLeft = playerOnTheRight ? _scittertooth.BoxRight : _scittertooth.BoxLeft - _player.Width;

        _input.LeftHeld = playerOnTheRight;
        _input.RightHeld = !playerOnTheRight;

        Step(240);

        Assert.True(_vitals.Health < _vitals.MaxHealth);
    }
}
