namespace Beacon.Web.Commands.Content;

/// <summary>Reads the embedded <c>dark_level_bands.json</c> into the Dark Level bands. Run it once at startup.</summary>
public sealed class LoadDarkLevelBands(
    OpenEmbeddedResource openEmbeddedResource,
    ParseDarkLevelBands parseDarkLevelBands
)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("dark_level_bands.json"));
        parseDarkLevelBands.Execute(reader.ReadToEnd());
    }
}
