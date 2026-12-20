namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class LoadTileset
{
    /// <summary>The colour treated as transparent in tile pictures, as in the game.</summary>
    private static readonly int TransparentArgb = Color.FromArgb(alpha: 255, red: 255, green: 0, blue: 255).ToArgb();

    /// <summary>Opens a PNG (plus optional sibling .json), turning magenta transparent, fully validated; throws before anything is returned if invalid.</summary>
    public TilesetSheet Execute(string pngPath)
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
            if (decoded.Width % TilesetSheet.CellSize != 0 || decoded.Height % TilesetSheet.CellSize != 0)
                throw new InvalidDataException($"Image size must be a multiple of {TilesetSheet.CellSize}px");
            image = new Bitmap(width: decoded.Width, height: decoded.Height);
            using var g = Graphics.FromImage(image);
            g.CompositingMode = CompositingMode.SourceCopy;
            g.DrawImage(image: decoded, x: 0, y: 0, width: decoded.Width, height: decoded.Height);
            ClearTransparentColor(image);
        }
        return new TilesetSheet(name: Path.GetFileNameWithoutExtension(pngPath), image)
        {
            Metadata = entries,
            Unrelated = others,
            PngPath = pngPath,
        };
    }

    private static void ClearTransparentColor(Bitmap image)
    {
        for (var y = 0; y < image.Height; y++)
            for (var x = 0; x < image.Width; x++)
                if (image.GetPixel(x, y).ToArgb() == TransparentArgb) image.SetPixel(x, y, color: Color.Transparent);
    }
}
