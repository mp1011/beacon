namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class SetTileMetadata
{
    /// <summary>Sets type and tags for a cell, creating the entry if needed and keeping any other fields. Blank tags are dropped. A
    /// slanted type gets a line from the bottom left to the top right if it has none, and any other type loses its line.</summary>
    public void Execute(TilesetSheet sheet, int x, int y, string type, IEnumerable<string> tags)
    {
        if (x < 0 || y < 0 || x >= sheet.TilesX || y >= sheet.TilesY) throw new ArgumentOutOfRangeException(paramName: "cell");
        if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException(message: "Type is required");
        var key = TilesetSheet.TileKey(x, y);
        var entry = sheet.Metadata.GetValueOrDefault(key) ?? [];
        entry["type"] = type.Trim();
        var list = new JsonArray();
        foreach (var tag in tags.Select(tag => tag.Trim()).Where(tag => tag.Length > 0)) list.Add(tag);
        entry["tags"] = list;
        if (!TilesetSheet.SlantedTypes.Contains(type.Trim()))
        {
            entry.Remove(TilesetSheet.LeftYKey);
            entry.Remove(TilesetSheet.RightYKey);
        }
        else
        {
            entry.TryAdd(propertyName: TilesetSheet.LeftYKey, value: 0.0);
            entry.TryAdd(propertyName: TilesetSheet.RightYKey, value: 1.0);
        }
        sheet.Metadata[key] = entry;
    }
}
