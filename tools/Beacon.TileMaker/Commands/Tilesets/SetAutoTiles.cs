namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class SetAutoTiles
{
    /// <summary>
    /// Makes a cell the upper left of an auto region of tilesX × tilesY cells. The two counts only mean something together, so
    /// with either blank both fields are removed. The cell needs a type first.
    /// </summary>
    public void Execute(TilesetSheet sheet, int x, int y, int? tilesX, int? tilesY)
    {
        if (sheet.MetadataAt(x, y) is not { } entry) throw new InvalidOperationException("The tile needs a type first");
        if (tilesX < 1) throw new ArgumentOutOfRangeException(nameof(tilesX));
        if (tilesY < 1) throw new ArgumentOutOfRangeException(nameof(tilesY));
        entry.Remove(TilesetSheet.AutoTilesXKey);
        entry.Remove(TilesetSheet.AutoTilesYKey);
        if (tilesX is not { } countX || tilesY is not { } countY) return;
        entry[TilesetSheet.AutoTilesXKey] = countX;
        entry[TilesetSheet.AutoTilesYKey] = countY;
    }
}
