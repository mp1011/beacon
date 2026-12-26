namespace Beacon.TileMaker.Tests;

/// <summary>The tile maker's Commands built the way the composition root builds them, with the call shapes the tests use.</summary>
public static class TileCommands
{
    private static readonly FindInsertArea FindArea = new();
    private static readonly InsertArtwork InsertCommand = new(FindArea);
    private static readonly ExtractTiles ExtractCommand = new(FindArea);
    private static readonly FindOccupiedCells OccupiedCommand = new(FindArea);
    private static readonly SetTileMetadata MetadataCommand = new();
    private static readonly SetAutoTiles TilesCommand = new();
    private static readonly ValidateAutoRegion ValidateCommand = new();
    private static readonly LoadTileset LoadCommand = new();
    private static readonly SaveTileset SaveCommand = new();

    public static TilesetSheet Load(string pngPath) => LoadCommand.Execute(pngPath);

    public static void Save(TilesetSheet sheet, string pngPath) => SaveCommand.Execute(sheet, pngPath);

    public static bool Insert(TilesetSheet sheet, Bitmap artwork) => InsertCommand.Execute(sheet, artwork);

    public static bool CanInsert(TilesetSheet sheet, Bitmap? artwork) =>
        artwork != null && FindArea.Execute(sheet, artworkPixels: artwork.Size) != null;

    public static Bitmap? ExtractSelected(TilesetSheet sheet, int tilesX, int tilesY) =>
        ExtractCommand.Execute(sheet, tilesX, tilesY);

    public static IReadOnlyList<Point> OccupiedCellsFor(TilesetSheet sheet, Bitmap artwork) =>
        OccupiedCommand.Execute(sheet, artwork);

    public static void SetMetadata(TilesetSheet sheet, int x, int y, string type, IEnumerable<string> tags) =>
        MetadataCommand.Execute(sheet, x, y, type, tags);

    public static void SetAutoTiles(TilesetSheet sheet, int x, int y, int? tilesX, int? tilesY) =>
        TilesCommand.Execute(sheet, x, y, tilesX, tilesY);

    public static void SetSlant(TilesetSheet sheet, int x, int y, double left, double right) =>
        new SetSlant().Execute(sheet, x, y, new Slant(LeftY: left, RightY: right));

    public static IReadOnlyList<string> ValidateAutoRegion(TilesetSheet sheet, int x, int y) =>
        ValidateCommand.Execute(sheet, x, y);
}
