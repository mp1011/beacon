namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class FindTileGroup
{
    /// <summary>The cells of the auto region that holds a cell, or the cell alone. A region that leaves the sheet is ignored.</summary>
    public Rectangle Execute(TilesetSheet sheet, Point cell)
    {
        for (var y = 0; y <= cell.Y; y++)
            for (var x = 0; x <= cell.X; x++)
            {
                if (sheet.AutoTilesAt(x, y) is not { } size) continue;
                var region = new Rectangle(location: new Point(x, y), size);
                if (region.Contains(cell) && region.Right <= sheet.TilesX && region.Bottom <= sheet.TilesY) return region;
            }
        return new Rectangle(location: cell, size: new Size(width: 1, height: 1));
    }
}
