namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the player's stats embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadPlayerStatsTests
{
    [Fact]
    public void TheEmbeddedStatsLoadAndLeaveThePlayerAbleToMove()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var player = provider.GetRequiredService<Player>();

        provider.GetRequiredService<LoadPlayerStats>().Execute();

        Assert.True(player.MoveSpeed > 0);
        Assert.True(player.JumpHeight > 0);
    }
}
