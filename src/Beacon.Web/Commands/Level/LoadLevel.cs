namespace Beacon.Web.Commands.Level;

/// <summary>
/// Loads the tile sheet and a numbered level (with its tile layers, if it has any) embedded in the web build, then starts
/// it (actors, camera and light).
/// </summary>
[ExceedsDependencyLimit("Loads the level, its layers and the tile sheets they reference.")]
public sealed class LoadLevel(
    ParseLevelMap parseLevelMap,
    ParseBitmapLevelMap parseBitmapLevelMap,
    ParseTileSheet parseTileSheet,
    ParseTileLayers parseTileLayers,
    StartLevel startLevel,
    OpenEmbeddedResource openEmbeddedResource)
{
    public void Execute(int number)
    {
        using (var reader = new StreamReader(openEmbeddedResource.Execute("tiles.pixels.json")))
        {
            parseTileSheet.Execute(name: TileSheet.DefaultName, image: "tiles.pixels.png", json: reader.ReadToEnd());
        }

        switch (number)
        {
            case 1:
                using (var reader = new StreamReader(openEmbeddedResource.Execute("level01.txt")))
                {
                    parseLevelMap.Execute(reader.ReadToEnd());
                }

                // After the level, which clears the layers of the one before it.
                using (var reader = new StreamReader(openEmbeddedResource.Execute("level01.layers.json")))
                {
                    parseTileLayers.Execute(reader.ReadToEnd());
                }

                break;
            case 2:
                using (var stream = openEmbeddedResource.Execute("level02.bmp"))
                using (var bytes = new MemoryStream())
                {
                    stream.CopyTo(bytes);
                    parseBitmapLevelMap.Execute(bytes.ToArray());
                }

                break;
            case 3:
                // The Light Test Map: a long flat hallway running from the Beacon into the dark.
                using (var reader = new StreamReader(openEmbeddedResource.Execute("level03.txt")))
                {
                    parseLevelMap.Execute(reader.ReadToEnd());
                }

                break;
            default:
                throw new ArgumentOutOfRangeException(
                    paramName: nameof(number),
                    actualValue: number,
                    message: "There is no level with this number."
                );
        }

        startLevel.Execute();
    }
}
