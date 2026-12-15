namespace Beacon.Web.Commands.Content;

/// <summary>Reads the embedded <c>jawbat.stats.json</c> onto the JawBat: its hitpoints, bite damage and stamina. Run it once at startup.</summary>
public sealed class LoadJawBatStats(OpenEmbeddedResource openEmbeddedResource, ParseJawBatStats parseJawBatStats, JawBat jawBat)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("jawbat.stats.json"));
        parseJawBatStats.Execute(jawBat: jawBat, json: reader.ReadToEnd());
    }
}
