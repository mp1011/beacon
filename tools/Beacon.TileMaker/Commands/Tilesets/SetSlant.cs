namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class SetSlant
{
    /// <summary>Sets the heights of a slanted cell's line at its left and right edges, 0 (bottom) to 1 (top).</summary>
    public void Execute(TilesetSheet sheet, int x, int y, Slant slant)
    {
        if (sheet.MetadataAt(x, y) is not { } entry || !TilesetSheet.SlantedTypes.Contains(sheet.TypeAt(x, y)))
        {
            throw new InvalidOperationException("The tile needs a slanted type first");
        }
        if (slant.LeftY is not (>= 0 and <= 1) || slant.RightY is not (>= 0 and <= 1))
        {
            throw new ArgumentOutOfRangeException(nameof(slant));
        }
        entry[TilesetSheet.LeftYKey] = slant.LeftY;
        entry[TilesetSheet.RightYKey] = slant.RightY;
    }
}
