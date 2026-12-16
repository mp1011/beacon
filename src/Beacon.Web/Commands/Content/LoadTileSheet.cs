namespace Beacon.Web.Commands.Content;

/// <summary>Loads the embedded tile sheet, which must happen before any level or world is placed.</summary>
public sealed class LoadTileSheet(ParseTileSheet parseTileSheet, OpenEmbeddedResource openEmbeddedResource)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("tiles.pixels.json"));
        parseTileSheet.Execute(name: TileSheet.DefaultName, image: "tiles.pixels.png", json: reader.ReadToEnd());
    }
}
