namespace Beacon.Core.Tests.Commands.Hud;

public class AdjustPlayerVitalsTests
{
    private readonly PlayerVitals _vitals = new() { Health = 2, MaxHealth = 4, Lights = 5 };

    private void Adjust(int change) => new AdjustPlayerVitals(_vitals).Execute(change);

    [Theory]
    [InlineData(1, 3, 6)]
    [InlineData(-1, 1, 4)]
    public void ChangesHealthAndLightsTogether(int change, int health, int lights)
    {
        Adjust(change);

        Assert.Equal(expected: (health, lights), actual: (_vitals.Health, _vitals.Lights));
    }

    [Fact]
    public void HealthStopsAtItsMaximumWhileLightsGoOn()
    {
        Adjust(3);

        Assert.Equal(expected: (4, 8), actual: (_vitals.Health, _vitals.Lights));
    }

    [Fact]
    public void BothStopAtZeroAndLightsAtTheirMaximum()
    {
        Adjust(-20);
        Assert.Equal(expected: (0, 0), actual: (_vitals.Health, _vitals.Lights));

        Adjust(20);
        Assert.Equal(expected: (4, PlayerVitals.MaxLights), actual: (_vitals.Health, _vitals.Lights));
    }
}
