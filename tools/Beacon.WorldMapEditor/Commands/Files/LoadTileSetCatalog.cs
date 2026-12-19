namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Finds the tile sets of the content folder and fills <see cref="EditorState.TileSetNames"/> (<c>tiles</c> first, then the
/// rest by name), <see cref="EditorState.TileSets"/> and the pictures of <see cref="WorldImages.TileSetImages"/>. A tile set
/// is a <c>&lt;name&gt;.pixels.json</c> straight in the folder whose cells are all two capital letters, at least one, with its
/// <c>&lt;name&gt;.pixels.png</c>; any other sheet, a JSON without its picture, and a broken file are left out. Call after
/// <see cref="LoadTileSheet"/>, which loads <c>tiles</c> itself.
/// </summary>
public sealed class LoadTileSetCatalog(
    TileMap tileMap,
    ParseTileSheet parseTileSheet,
    WorldImages images,
    LoadTileImage loadImage)
{
    private const string JsonSuffix = ".pixels.json";

    public void Execute(EditorState state, string contentDirectory)
    {
        foreach (var image in images.TileSetImages.Values)
        {
            image.Dispose();
        }

        images.TileSetImages.Clear();
        state.TileSets.Clear();
        state.TileSetNames.Clear();
        state.TileSetNames.Add(TileSheet.DefaultName);
        state.TileSets[TileSheet.DefaultName] = tileMap.Sheets[TileSheet.DefaultName];

        var others = Directory.GetFiles(path: contentDirectory, searchPattern: "*" + JsonSuffix)
            .Select(path => Path.GetFileName(path)[..^JsonSuffix.Length])
            .Where(name => name != TileSheet.DefaultName)
            .OrderBy(keySelector: name => name, comparer: StringComparer.OrdinalIgnoreCase);
        foreach (var name in others)
        {
            if (TryLoad(contentDirectory, name) is { } image)
            {
                state.TileSetNames.Add(name);
                state.TileSets[name] = tileMap.Sheets[name];
                images.TileSetImages[name] = image;
            }
        }
    }

    /// <summary>The set's picture, or null, leaving the tile map without the sheet, if it is not a tile set.</summary>
    private Bitmap? TryLoad(string contentDirectory, string name)
    {
        var imagePath = Path.Combine(contentDirectory, name + ".pixels.png");
        if (!File.Exists(imagePath))
        {
            return null;
        }

        try
        {
            parseTileSheet.Execute(
                name,
                image: name + ".pixels.png",
                json: File.ReadAllText(Path.Combine(contentDirectory, name + JsonSuffix))
            );
            if (tileMap.Sheets[name].Types.Count == 0)
            {
                tileMap.Sheets.Remove(name);
                return null;
            }

            return loadImage.Execute(imagePath);
        }
        catch (Exception exception) when (
            exception is FormatException or JsonException or InvalidOperationException or KeyNotFoundException
                or IOException or ArgumentException or OutOfMemoryException)
        {
            tileMap.Sheets.Remove(name);
            return null;
        }
    }
}
