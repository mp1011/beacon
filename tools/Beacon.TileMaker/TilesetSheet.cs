namespace Beacon.TileMaker;

/// <summary>In-memory editable tileset: a named transparent bitmap of 16px cells plus the selected cell.</summary>
public sealed class TilesetSheet : IDisposable
{
    public const int CellSize = 16;
    public const int MaxTiles = 64;

    public string Name { get; }
    public Bitmap Image { get; private set; }
    public Point? Selected { get; private set; }
    public int TilesX => Image.Width / CellSize;
    public int TilesY => Image.Height / CellSize;

    public TilesetSheet(string name, int tilesX, int tilesY)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException(message: "Name is required");
        if (tilesX < 1 || tilesY < 1) throw new ArgumentOutOfRangeException(paramName: "size");
        Name = name.Trim();
        Image = new Bitmap(width: tilesX * CellSize, height: tilesY * CellSize);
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

    /// <summary>Destination rectangle in tile coordinates for artwork placed at the selection, or null if nothing is selected or it does not fit.</summary>
    public Rectangle? InsertArea(Size artworkPixels)
    {
        if (Selected is not { } cell) return null;
        if (artworkPixels.Width < 1 || artworkPixels.Height < 1) return null;
        var area = new Rectangle(
            x: cell.X,
            y: cell.Y,
            width: (artworkPixels.Width + CellSize - 1) / CellSize,
            height: (artworkPixels.Height + CellSize - 1) / CellSize
        );
        return area.Right <= TilesX && area.Bottom <= TilesY ? area : null;
    }

    public bool CanInsert(Bitmap? artwork) => artwork != null && InsertArea(artwork.Size) != null;

    /// <summary>Copies the pixels of a tilesX × tilesY block starting at the selected cell; null if nothing is selected or the block does not fit.</summary>
    public Bitmap? ExtractSelected(int tilesX, int tilesY)
    {
        var wanted = new Size(width: tilesX * CellSize, height: tilesY * CellSize);
        if (InsertArea(wanted) is not { } area) return null;
        var block = new Rectangle(
            x: area.X * CellSize,
            y: area.Y * CellSize,
            width: area.Width * CellSize,
            height: area.Height * CellSize
        );
        return Image.Clone(rect: block, format: PixelFormat.Format32bppArgb);
    }

    /// <summary>Cells in the destination that already hold pixels or metadata.</summary>
    public IReadOnlyList<Point> OccupiedCellsFor(Bitmap artwork)
    {
        if (InsertArea(artwork.Size) is not { } area) return [];
        var occupied = new List<Point>();
        for (var y = area.Top; y < area.Bottom; y++)
            for (var x = area.Left; x < area.Right; x++)
                if (metadata.ContainsKey(TileKey(x: x, y: y)) || HasPixels(cellX: x, cellY: y))
                    occupied.Add(new Point(x: x, y: y));
        return occupied;
    }

    private bool HasPixels(int cellX, int cellY)
    {
        for (var y = cellY * CellSize; y < (cellY + 1) * CellSize; y++)
            for (var x = cellX * CellSize; x < (cellX + 1) * CellSize; x++)
                if (Image.GetPixel(x, y).A != 0) return true;
        return false;
    }

    /// <summary>Copies the artwork's native pixels at the selected cell. Returns false (sheet untouched) if it does not fit.</summary>
    public bool Insert(Bitmap artwork)
    {
        if (InsertArea(artwork.Size) is not { } area) return false;
        using var g = Graphics.FromImage(Image);
        g.CompositingMode = CompositingMode.SourceCopy;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        // Clear whole destination cells first so partial artwork leaves no stale pixels.
        var origin = new Point(x: area.X * CellSize, y: area.Y * CellSize);
        var cellsSize = new Size(width: area.Width * CellSize, height: area.Height * CellSize);
        var cells = new Rectangle(location: origin, size: cellsSize);
        g.FillRectangle(Brushes.Transparent, rect: cells);
        g.DrawImage(
            image: artwork,
            destRect: new Rectangle(location: origin, size: artwork.Size),
            srcRect: new Rectangle(location: Point.Empty, size: artwork.Size),
            srcUnit: GraphicsUnit.Pixel
        );
        return true;
    }

    private Dictionary<string, JsonObject> metadata = [];
    private Dictionary<string, JsonNode> unrelated = [];

    /// <summary>Sidecar entry key for a cell: row letter then column letter (AA, AB, ... BA).</summary>
    public static string TileKey(int x, int y) => $"{(char)('A' + y)}{(char)('A' + x)}";

    public JsonObject? MetadataAt(int x, int y) => metadata.GetValueOrDefault(TileKey(x, y));

    public static readonly IReadOnlyList<string> KnownTypes = ["background", "solid", "water", "platform", "window"];

    public string? TypeAt(int x, int y) => MetadataAt(x, y)?["type"]?.GetValue<string>();

    public IReadOnlyList<string> TagsAt(int x, int y) =>
        MetadataAt(x, y)?["tags"] is JsonArray tags
            ? [.. tags.Select(tag => tag?.GetValue<string>()).OfType<string>()]
            : [];

    /// <summary>Sets type and tags for a cell, creating the entry if needed and keeping any other fields. Blank tags are dropped.</summary>
    public void SetMetadata(int x, int y, string type, IEnumerable<string> tags)
    {
        if (x < 0 || y < 0 || x >= TilesX || y >= TilesY) throw new ArgumentOutOfRangeException(paramName: "cell");
        if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException(message: "Type is required");
        var key = TileKey(x, y);
        var entry = metadata.GetValueOrDefault(key) ?? [];
        entry["type"] = type.Trim();
        var list = new JsonArray();
        foreach (var tag in tags.Select(tag => tag.Trim()).Where(tag => tag.Length > 0)) list.Add(tag);
        entry["tags"] = list;
        metadata[key] = entry;
    }

    public string? AutoGroupAt(int x, int y) => MetadataAt(x, y)?["auto_group"]?.GetValue<string>();

    /// <summary>The names of the cells auto tiling may place on a side of this one.</summary>
    public IReadOnlyList<string> AutoTilesAt(int x, int y, AutoSide side) =>
        MetadataAt(x, y)?[AutoKey(side)] is JsonArray names
            ? [.. names.Select(name => name?.GetValue<string>()).OfType<string>()]
            : [];

    /// <summary>Sets a cell's auto group; a blank one removes the field. The cell needs a type first.</summary>
    public void SetAutoGroup(int x, int y, string group)
    {
        var name = group.Trim();
        SetOrRemove(x, y, key: "auto_group", value: name.Length > 0 ? JsonValue.Create(name) : null);
    }

    /// <summary>
    /// Sets the cells auto tiling may place on a side of this one, in capitals and without blanks or repeats; with none left
    /// the field is removed. The cell needs a type first.
    /// </summary>
    public void SetAutoTiles(int x, int y, AutoSide side, IEnumerable<string> names)
    {
        var list = new JsonArray();
        var cells = names.Select(name => name.Trim().ToUpperInvariant()).Where(name => name.Length > 0);
        foreach (var name in cells.Distinct()) list.Add(name);
        SetOrRemove(x, y, key: AutoKey(side), value: list.Count > 0 ? list : null);
    }

    /// <summary>Whether a name such as AB is a cell of this sheet.</summary>
    public bool HasCell(string name) =>
        name.Length == 2 && name[0] >= 'A' && name[0] - 'A' < TilesY && name[1] >= 'A' && name[1] - 'A' < TilesX;

    private static string AutoKey(AutoSide side) => $"auto_{side.ToString().ToLowerInvariant()}";

    private void SetOrRemove(int x, int y, string key, JsonNode? value)
    {
        if (MetadataAt(x, y) is not { } entry) throw new InvalidOperationException("The tile needs a type first");
        if (value == null) entry.Remove(key);
        else entry[key] = value;
    }

    /// <summary>The colour treated as transparent in tile pictures, as in the game.</summary>
    private static readonly int TransparentArgb = Color.FromArgb(alpha: 255, red: 255, green: 0, blue: 255).ToArgb();

    private static void ClearTransparentColor(Bitmap image)
    {
        for (var y = 0; y < image.Height; y++)
            for (var x = 0; x < image.Width; x++)
                if (image.GetPixel(x, y).ToArgb() == TransparentArgb) image.SetPixel(x, y, color: Color.Transparent);
    }

    /// <summary>Opens a PNG (plus optional sibling .json), turning magenta transparent, fully validated; throws before anything is returned if invalid.</summary>
    public static TilesetSheet Load(string pngPath)
    {
        var entries = new Dictionary<string, JsonObject>();
        var others = new Dictionary<string, JsonNode>();
        var jsonPath = Path.ChangeExtension(pngPath, extension: ".json");
        if (File.Exists(jsonPath))
        {
            var parsed = JsonNode.Parse(File.ReadAllText(jsonPath));
            if (parsed is not JsonObject root) throw new InvalidDataException("Sidecar JSON must be an object");
            foreach (var (key, value) in root)
            {
                if (value is JsonObject entry) entries[key] = entry.DeepClone().AsObject();
                else if (value != null) others[key] = value.DeepClone();
            }
        }
        Bitmap image;
        using (var stream = File.OpenRead(pngPath))
        using (var decoded = new Bitmap(stream))
        {
            if (decoded.Width % CellSize != 0 || decoded.Height % CellSize != 0)
                throw new InvalidDataException($"Image size must be a multiple of {CellSize}px");
            image = new Bitmap(width: decoded.Width, height: decoded.Height);
            using var g = Graphics.FromImage(image);
            g.CompositingMode = CompositingMode.SourceCopy;
            g.DrawImage(image: decoded, x: 0, y: 0, width: decoded.Width, height: decoded.Height);
            ClearTransparentColor(image);
        }
        var sheet = new TilesetSheet(
            name: Path.GetFileNameWithoutExtension(pngPath),
            tilesX: image.Width / CellSize,
            tilesY: image.Height / CellSize
        );
        sheet.Image.Dispose();
        sheet.Image = image;
        sheet.metadata = entries;
        sheet.unrelated = others;
        sheet.PngPath = pngPath;
        return sheet;
    }

    /// <summary>Where Load read this sheet from or Save last wrote it; null for a new unsaved sheet.</summary>
    public string? PngPath { get; private set; }

    /// <summary>
    /// Writes the PNG and sibling .json as a pair. Both are staged first, so a failure leaves any existing pair
    /// untouched and the in-memory sheet unchanged, allowing a retry. Throws on failure.
    /// </summary>
    public void Save(string pngPath)
    {
        var jsonPath = Path.ChangeExtension(pngPath, extension: ".json");
        var stamp = Guid.NewGuid().ToString("N");
        string[] staged = [pngPath + ".new" + stamp, jsonPath + ".new" + stamp];
        string[] backups = [pngPath + ".old" + stamp, jsonPath + ".old" + stamp];
        string[] targets = [pngPath, jsonPath];
        var moved = new List<int>();
        try
        {
            Image.Save(filename: staged[0], format: ImageFormat.Png);
            var root = new JsonObject();
            foreach (var (key, value) in metadata) root[key] = value.DeepClone();
            foreach (var (key, value) in unrelated) root[key] = value.DeepClone();
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(path: staged[1], contents: root.ToJsonString(options));
            for (var i = 0; i < 2; i++)
            {
                if (File.Exists(targets[i])) File.Move(sourceFileName: targets[i], destFileName: backups[i]);
                moved.Add(i);
                File.Move(sourceFileName: staged[i], destFileName: targets[i]);
            }
        }
        catch
        {
            // Restore whatever was displaced so the old pair stays consistent.
            foreach (var i in moved)
            {
                if (File.Exists(targets[i])) File.Delete(path: targets[i]);
                if (File.Exists(backups[i])) File.Move(sourceFileName: backups[i], destFileName: targets[i]);
            }
            throw;
        }
        finally
        {
            foreach (var leftover in staged.Concat(backups)) if (File.Exists(leftover)) File.Delete(path: leftover);
        }
        PngPath = pngPath;
    }

    public void Dispose() => Image.Dispose();
}
