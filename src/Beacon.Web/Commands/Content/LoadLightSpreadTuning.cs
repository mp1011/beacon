namespace Beacon.Web.Commands.Content;

/// <summary>Reads the embedded <c>light_spread.json</c> into the light spread tuning. Run it before the world loads.</summary>
public sealed class LoadLightSpreadTuning(
    OpenEmbeddedResource openEmbeddedResource,
    ParseLightSpreadTuning parseLightSpreadTuning
)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("light_spread.json"));
        parseLightSpreadTuning.Execute(reader.ReadToEnd());
    }
}
