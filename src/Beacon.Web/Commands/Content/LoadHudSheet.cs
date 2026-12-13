namespace Beacon.Web.Commands.Content;

/// <summary>Reads the embedded <c>hud.pixels.json</c> into the HUD sheet. The texture is loaded separately.</summary>
public sealed class LoadHudSheet(OpenEmbeddedResource openEmbeddedResource, ParseHudSheet parseHudSheet)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("hud.pixels.json"));
        parseHudSheet.Execute(reader.ReadToEnd());
    }
}
