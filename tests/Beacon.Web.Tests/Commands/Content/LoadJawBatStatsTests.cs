namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the JawBat's stats embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadJawBatStatsTests
{
    [Fact]
    public void TheEmbeddedStatsLoadAndFillTheJawBatUp()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var jawBat = provider.GetRequiredService<JawBat>();

        provider.GetRequiredService<LoadJawBatStats>().Execute();

        Assert.True(jawBat.MaxHealth > 0);
        Assert.Equal(expected: jawBat.MaxHealth, actual: jawBat.Health);
        Assert.Equal(expected: jawBat.MaxStamina, actual: jawBat.Stamina);
    }
}
