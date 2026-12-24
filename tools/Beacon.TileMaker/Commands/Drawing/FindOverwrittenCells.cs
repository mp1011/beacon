namespace Beacon.TileMaker.Commands.Drawing;

public sealed class FindOverwrittenCells(FindInsertArea findInsertArea, FindOccupiedCells findOccupiedCells)
{
    /// <summary>The occupied cells that inserting would overwrite; none when the tile goes back to where it was opened from.</summary>
    public IReadOnlyList<Point> Execute(TilesetSheet sheet, TileCanvas canvas)
    {
        if (findInsertArea.Execute(sheet, artworkPixels: canvas.Image.Size) is not { } area) return [];
        if (canvas.Source == new TileSource(sheet, Cells: area)) return [];
        return findOccupiedCells.Execute(sheet, artwork: canvas.Image);
    }
}
