namespace Beacon.TileMaker.Models.Tilesets;

/// <summary>In-memory editable tileset: a named transparent bitmap of 16px cells, the selected cell and the sidecar metadata.</summary>
public sealed class TilesetSheet : IDisposable
{
    public const int CellSize = 16;
    public const int MaxTiles = 64;

    /// <summary>The sidecar fields holding the size of the auto region a cell is the upper left of.</summary>
    public const string AutoTilesXKey = "auto_tiles_x";
    public const string AutoTilesYKey = "auto_tiles_y";

    /// <summary>The sidecar fields holding the heights of a slanted cell's line, 0 (bottom) to 1 (top), at its left and right edges.</summary>
    public const string LeftYKey = "left_y";
    public const string RightYKey = "right_y";

    /// <summary>The types that have a line. Declared before <see cref="KnownTypes"/>, which includes them.</summary>
    public static readonly IReadOnlyList<string> SlantedTypes = ["slant_floor", "slant_ceiling", "slant_floor_platform"];

    public static readonly IReadOnlyList<string> KnownTypes = [
        "background", "solid", "water", "platform", "window", .. SlantedTypes,
    ];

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

    public JsonObject? MetadataAt(int x, int y) => Metadata.GetValueOrDefault(TileKey(x, y));

    public string? TypeAt(int x, int y) => MetadataAt(x, y)?["type"]?.GetValue<string>();

    public IReadOnlyList<string> TagsAt(int x, int y) =>
        MetadataAt(x, y)?["tags"] is JsonArray tags
            ? [.. tags.Select(tag => tag?.GetValue<string>()).OfType<string>()]
            : [];

    /// <summary>The line of a cell of a slanted type; null for any other, or when a height is missing.</summary>
    public Slant? SlantAt(int x, int y) =>
        MetadataAt(x, y) is { } entry && SlantedTypes.Contains(TypeAt(x, y))
        && entry[LeftYKey] is JsonValue left && left.TryGetValue(out double leftY)
        && entry[RightYKey] is JsonValue right && right.TryGetValue(out double rightY)
            ? new Slant(LeftY: leftY, RightY: rightY)
            : null;

    /// <summary>The size in cells of the auto region a cell is the upper left of; null if it starts none.</summary>
    public Size? AutoTilesAt(int x, int y) =>
        MetadataAt(x, y) is { } entry
        && entry[AutoTilesXKey] is JsonValue countX && countX.TryGetValue(out int tilesX) && tilesX > 0
        && entry[AutoTilesYKey] is JsonValue countY && countY.TryGetValue(out int tilesY) && tilesY > 0
            ? new Size(width: tilesX, height: tilesY)
            : null;

    public void Dispose() => Image.Dispose();
}
