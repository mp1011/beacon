namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the Dark Level bands embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadDarkLevelBandsTests
{
    [Fact]
    public void TheEmbeddedBandsLoad()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

        provider.GetRequiredService<LoadDarkLevelBands>().Execute();

        Assert.Equal(
            expected: DarkLevelBands.BandCount,
            actual: provider.GetRequiredService<DarkLevelBands>().Bands.Count
        );
    }
}
