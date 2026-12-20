namespace Beacon.TileMaker.Models.Tilesets;

/// <summary>In-memory editable tileset: a named transparent bitmap of 16px cells, the selected cell and the sidecar metadata.</summary>
public sealed class TilesetSheet : IDisposable
{
    public const int CellSize = 16;
    public const int MaxTiles = 64;

    public static readonly IReadOnlyList<string> KnownTypes = ["background", "solid", "water", "platform", "window"];

    public string Name { get; }
    public Bitmap Image { get; private set; }
    public Point? Selected { get; private set; }
    public int TilesX => Image.Width / CellSize;
    public int TilesY => Image.Height / CellSize;

    /// <summary>Per-cell sidecar entries, keyed by <see cref="TileKey"/>.</summary>
    public Dictionary<string, JsonObject> Metadata { get; init; } = [];

    /// <summary>Sidecar members that are not cell entries, written back untouched.</summary>
    public Dictionary<string, JsonNode> Unrelated { get; init; } = [];

    /// <summary>Where the sheet was read from or last written; null for a new unsaved sheet.</summary>
    public string? PngPath { get; set; }

    public TilesetSheet(string name, int tilesX, int tilesY)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException(message: "Name is required");
        if (tilesX < 1 || tilesY < 1) throw new ArgumentOutOfRangeException(paramName: "size");
        Name = name.Trim();
        Image = new Bitmap(width: tilesX * CellSize, height: tilesY * CellSize);
    }

    /// <summary>A sheet that takes ownership of an existing bitmap whose sides are multiples of the cell size.</summary>
    public TilesetSheet(string name, Bitmap image) : this(
        name,
        tilesX: image.Width / CellSize,
        tilesY: image.Height / CellSize
    )
    {
        Image.Dispose();
        Image = image;
    }

    /// <summary>Resizes, keeping cells in the overlapping area. A selection outside the new bounds is cleared.</summary>
    public void Resize(int tilesX, int tilesY)
    {
        if (tilesX < 1 || tilesY < 1) throw new ArgumentOutOfRangeException(paramName: "size");
        if (tilesX == TilesX && tilesY == TilesY) return;
        var resized = new Bitmap(width: tilesX * CellSize, height: tilesY * CellSize);
        using (var g = Graphics.FromImage(resized))
        {
            g.CompositingMode = CompositingMode.SourceCopy;
            var width = Math.Min(Image.Width, resized.Width);
            var height = Math.Min(Image.Height, resized.Height);
            var area = new Rectangle(x: 0, y: 0, width, height);
            g.DrawImage(Image, destRect: area, srcRect: area, srcUnit: GraphicsUnit.Pixel);
        }
        Image.Dispose();
        Image = resized;
        if (Selected is { } cell && (cell.X >= tilesX || cell.Y >= tilesY)) Selected = null;
    }

    /// <summary>Selects the cell containing the pixel position within the sheet; false (selection unchanged) if outside.</summary>
    public bool SelectAt(int pixelX, int pixelY)
    {
        if (pixelX < 0 || pixelY < 0 || pixelX >= Image.Width || pixelY >= Image.Height) return false;
        Selected = new Point(x: pixelX / CellSize, y: pixelY / CellSize);
        return true;
    }

    /// <summary>Sidecar entry key for a cell: row letter then column letter (AA, AB, ... BA).</summary>
    public static string TileKey(int x, int y) => $"{(char)('A' + y)}{(char)('A' + x)}";

    /// <summary>Whether a name such as AB is a cell of this sheet.</summary>
    public bool HasCell(string name) =>
        name.Length == 2 && name[0] >= 'A' && name[0] - 'A' < TilesY && name[1] >= 'A' && name[1] - 'A' < TilesX;

    public JsonObject? MetadataAt(int x, int y) => Metadata.GetValueOrDefault(TileKey(x, y));

    public string? TypeAt(int x, int y) => MetadataAt(x, y)?["type"]?.GetValue<string>();

    public IReadOnlyList<string> TagsAt(int x, int y) =>
        MetadataAt(x, y)?["tags"] is JsonArray tags
            ? [.. tags.Select(tag => tag?.GetValue<string>()).OfType<string>()]
            : [];

    public string? AutoGroupAt(int x, int y) => MetadataAt(x, y)?["auto_group"]?.GetValue<string>();

    /// <summary>The names of the cells auto tiling may place on a side of this one.</summary>
    public IReadOnlyList<string> AutoTilesAt(int x, int y, AutoSide side) =>
        MetadataAt(x, y)?[AutoKey(side)] is JsonArray names
            ? [.. names.Select(name => name?.GetValue<string>()).OfType<string>()]
            : [];

    /// <summary>The sidecar field holding the cells auto tiling may place on a side.</summary>
    public static string AutoKey(AutoSide side) => $"auto_{side.ToString().ToLowerInvariant()}";

    public void Dispose() => Image.Dispose();
}
