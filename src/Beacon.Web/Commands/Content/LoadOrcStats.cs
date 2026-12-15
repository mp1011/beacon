namespace Beacon.Web.Commands.Content;

/// <summary>Reads the embedded <c>orc.stats.json</c> onto the orc: its hitpoints, damage and stamina. Run it once at startup.</summary>
public sealed class LoadOrcStats(OpenEmbeddedResource openEmbeddedResource, ParseOrcStats parseOrcStats, Orc orc)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("orc.stats.json"));
        parseOrcStats.Execute(orc: orc, json: reader.ReadToEnd());
    }
}
