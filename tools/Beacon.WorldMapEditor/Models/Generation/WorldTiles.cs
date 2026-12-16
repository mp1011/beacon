namespace Beacon.WorldMapEditor.Models.Generation;

/// <summary>
/// The whole world's tile ids, indexed <c>[x, y - TopY]</c>. Ids are cells of the <c>tiles</c> sheet; 0 is empty.
/// </summary>
public sealed record WorldTiles(int TopY, int[,] Tiles)
{
    public const int Empty = 0;

    /// <summary>Tile AA.</summary>
    public const int Ground = 1;

    /// <summary>Tile CB.</summary>
    public const int Water = 18;

    public int Width => Tiles.GetLength(0);

    public int Height => Tiles.GetLength(1);

    public int BottomY => TopY + Height;

    public int At(int x, int y) => Tiles[x, y - TopY];
}
