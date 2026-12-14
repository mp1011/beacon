namespace Beacon.Web.Commands.Content;

/// <summary>Reads the embedded <c>beacon</c> JSON into the sheet every Beacon draws from. The texture is loaded separately.</summary>
public sealed class LoadBeaconSprite(
    OpenEmbeddedResource openEmbeddedResource,
    ParseSpriteSheet parseSpriteSheet,
    BeaconSheets beaconSheets)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("beacon.pixels.json"));
        beaconSheets.Sheets = [parseSpriteSheet.Execute(json: reader.ReadToEnd(), image: "beacon.pixels.png")];
    }
}
