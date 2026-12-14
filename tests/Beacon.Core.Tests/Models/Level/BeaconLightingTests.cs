namespace Beacon.Core.Tests.Models.Level;

public class BeaconLightingTests
{
    [Fact]
    public void ProgressIsTheShareOfTheRequiredStepsHeldAndNeverMoreThanOne()
    {
        var lighting = new BeaconLighting { StepsHeld = BeaconLighting.StepsRequired / 4 };
        Assert.Equal(expected: 0.25f, actual: lighting.Progress, tolerance: 0.001f);

        lighting.StepsHeld = BeaconLighting.StepsRequired * 2;
        Assert.Equal(expected: 1f, actual: lighting.Progress);
    }
}
