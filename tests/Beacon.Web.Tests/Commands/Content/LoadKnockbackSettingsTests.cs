namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the knockback settings embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadKnockbackSettingsTests
{
    [Fact]
    public void TheEmbeddedSettingsLoad()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

        provider.GetRequiredService<LoadKnockbackSettings>().Execute();

        var settings = provider.GetRequiredService<KnockbackSettings>();
        Assert.True(settings.Speed > 0);
        Assert.True(settings.Steps > 0);
    }
}
