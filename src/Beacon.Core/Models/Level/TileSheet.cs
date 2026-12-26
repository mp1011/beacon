namespace Beacon.Core.Models.Level;

/// <summary>
/// A tile sheet's description: what each cell is. Cells are numbered row-major from 1 (AA = 1, AB = 2, ...), so a tile
/// id of 0 is reserved for an empty tile. <see cref="Image"/> is the picture the cells are cut from, in
/// <see cref="TileMap.TileSize"/> pixel squares.
/// </summary>
public sealed record TileSheet(string Name, string Image, int Columns, IReadOnlyDictionary<int, TileType> Types)
{
    /// <summary>The name level parsers give the one sheet every region uses.</summary>
    public const string DefaultName = "tiles";

    /// <summary>The colour of a tile picture that is shown as transparent.</summary>
    public static readonly (byte Red, byte Green, byte Blue) TransparentColor = (Red: 255, Green: 0, Blue: 255);

    /// <summary>The auto region of every tile that is in one, by id.</summary>
    public IReadOnlyDictionary<int, AutoTileRegion> AutoTiles { get; init; } = new Dictionary<int, AutoTileRegion>();

    /// <summary>The line of every tile of a slanted type, by id.</summary>
    public IReadOnlyDictionary<int, Slant> Slants { get; init; } = new Dictionary<int, Slant>();

    /// <summary>The shape of a tile the sheet describes.</summary>
    public TileShape ShapeOf(int id) => new(Types[id], Slants.GetValueOrDefault(id));

    /// <summary>The id of tile AH, the wall of the text and bitmap levels.</summary>
    public const int WallTile = 8;

    /// <summary>The cell of the image that draws a tile id (1 = top left, row-major).</summary>
    public PixelRect SourceRegion(int id) => new(
        X: (id - 1) % Columns * TileMap.TileSize,
        Y: (id - 1) / Columns * TileMap.TileSize,
        Width: TileMap.TileSize,
        Height: TileMap.TileSize
    );
}
