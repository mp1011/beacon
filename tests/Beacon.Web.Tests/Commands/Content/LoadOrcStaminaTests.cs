namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the orc's stamina embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadOrcStaminaTests
{
    [Fact]
    public void TheEmbeddedStaminaLoadsAndFillsTheOrcUp()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var orc = provider.GetRequiredService<Orc>();

        provider.GetRequiredService<LoadOrcStamina>().Execute();

        Assert.True(orc.MaxStamina > 0);
        Assert.Equal(expected: orc.MaxStamina, actual: orc.Stamina);
        Assert.Contains(expected: EnemyActions.Attack, collection: orc.StaminaCosts.Keys);
    }
}
