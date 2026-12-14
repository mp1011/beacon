namespace Beacon.Core.Tests.Commands.Hud;

public class AdjustPlayerHealthTests
{
    private readonly PlayerVitals _vitals = new() { Health = 2, MaxHealth = 4, LightCharges = 5 };

    private void Adjust(int change) => new AdjustPlayerHealth(_vitals).Execute(change);

    [Theory]
    [InlineData(1, 3)]
    [InlineData(-1, 1)]
    public void ChangesHealthAndLeavesLightChargesAlone(int change, int health)
    {
        Adjust(change);

        Assert.Equal(expected: (health, 5), actual: (_vitals.Health, _vitals.LightCharges));
    }

    [Fact]
    public void HealthStopsAtZeroAndAtItsMaximum()
    {
        Adjust(-20);
        Assert.Equal(expected: 0, actual: _vitals.Health);

        Adjust(20);
        Assert.Equal(expected: 4, actual: _vitals.Health);
        Assert.Equal(expected: 5, actual: _vitals.LightCharges);
    }
}
