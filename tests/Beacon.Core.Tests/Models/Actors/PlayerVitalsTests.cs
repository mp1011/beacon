namespace Beacon.Core.Tests.Models.Actors;

public class PlayerVitalsTests
{
    [Fact]
    public void SpendingALightChargeTakesOneAndSucceeds()
    {
        var vitals = new PlayerVitals { LightCharges = 3 };

        Assert.True(vitals.TrySpendLightCharge());
        Assert.Equal(expected: 2, actual: vitals.LightCharges);
    }

    [Fact]
    public void SpendingWithNoneLeftFailsAndChangesNothing()
    {
        var vitals = new PlayerVitals { LightCharges = 0 };

        Assert.False(vitals.TrySpendLightCharge());
        Assert.Equal(expected: 0, actual: vitals.LightCharges);
    }

    [Fact]
    public void GainingALightChargeAddsOneUpToTheMaximum()
    {
        var vitals = new PlayerVitals { LightCharges = PlayerVitals.MaxLightCharges - 1 };

        vitals.GainLightCharge();
        Assert.Equal(expected: PlayerVitals.MaxLightCharges, actual: vitals.LightCharges);

        vitals.GainLightCharge();
        Assert.Equal(expected: PlayerVitals.MaxLightCharges, actual: vitals.LightCharges);
    }
}
