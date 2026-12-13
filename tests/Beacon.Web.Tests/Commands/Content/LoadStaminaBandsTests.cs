namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the stamina bands embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadStaminaBandsTests
{
    [Fact]
    public void TheEmbeddedBandsLoad()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

        provider.GetRequiredService<LoadStaminaBands>().Execute();

        Assert.NotEmpty(provider.GetRequiredService<StaminaBands>().Bands);
    }
}
