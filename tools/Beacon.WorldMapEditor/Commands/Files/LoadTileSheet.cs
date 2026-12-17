namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>Reads the description of the <c>tiles</c> sheet, <c>tiles.pixels.json</c>.</summary>
public sealed class LoadTileSheet(TileMap tileMap, ParseTileSheet parseTileSheet)
{
    public TileSheet Execute(string contentDirectory)
    {
        var json = File.ReadAllText(Path.Combine(contentDirectory, path2: "tiles.pixels.json"));
        parseTileSheet.Execute(name: TileSheet.DefaultName, image: "tiles.pixels.png", json);
        return tileMap.Sheets[TileSheet.DefaultName];
    }
}
