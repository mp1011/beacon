namespace Beacon.Web.Commands.Content;

/// <summary>Reads the embedded <c>player.stats.json</c> onto the player: their movement, jump and stomp tuning. Run it once at startup.</summary>
public sealed class LoadPlayerStats(OpenEmbeddedResource openEmbeddedResource, ParsePlayerStats parsePlayerStats, Player player)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("player.stats.json"));
        parsePlayerStats.Execute(player: player, json: reader.ReadToEnd());
    }
}
