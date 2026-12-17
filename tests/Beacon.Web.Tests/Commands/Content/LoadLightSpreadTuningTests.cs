namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the light spread tuning embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadLightSpreadTuningTests
{
    [Fact]
    public void TheEmbeddedTuningLoads()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

        provider.GetRequiredService<LoadLightSpreadTuning>().Execute();

        var tuning = provider.GetRequiredService<LightSpreadTuning>();
        Assert.True(tuning.Absorption > 0 && tuning.DistanceScale > 0);
    }
}
