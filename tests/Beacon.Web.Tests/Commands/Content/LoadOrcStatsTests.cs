namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the orc's stats embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadOrcStatsTests
{
    [Fact]
    public void TheEmbeddedStatsLoadAndFillTheOrcUp()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var orc = provider.GetRequiredService<Orc>();

        provider.GetRequiredService<LoadOrcStats>().Execute();

        Assert.True(orc.MaxStamina > 0);
        Assert.Equal(expected: orc.MaxStamina, actual: orc.Stamina);
        Assert.Contains(expected: EnemyActions.Attack, collection: orc.StaminaCosts.Keys);
        Assert.True(orc.MaxHealth > 0);
        Assert.Equal(expected: orc.MaxHealth, actual: orc.Health);
    }
}
