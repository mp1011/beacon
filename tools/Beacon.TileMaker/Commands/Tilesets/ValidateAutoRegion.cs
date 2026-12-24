namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class ValidateAutoRegion
{
    /// <summary>
    /// Checks the auto region that starts at a cell, returning one message per problem and none when it is fine or there is no
    /// region. The world map editor skips a region that leaves the sheet, holds a cell with no type or overlaps an earlier one.
    /// </summary>
    public IReadOnlyList<string> Execute(TilesetSheet sheet, int x, int y)
    {
        if (RegionAt(sheet, x, y) is not { } region) return [];
        var name = TilesetSheet.TileKey(x, y);
        if (region.Right > sheet.TilesX || region.Bottom > sheet.TilesY)
            return [$"The auto tiles of {name} go past the edge of the sheet"];

        var messages = new List<string>();
        var cells =
            from row in Enumerable.Range(start: 0, count: sheet.TilesY)
            from column in Enumerable.Range(start: 0, count: sheet.TilesX)
            select new Point(x: column, y: row);
        foreach (var cell in cells)
        {
            var key = TilesetSheet.TileKey(x: cell.X, y: cell.Y);
            if (region.Contains(cell) && sheet.TypeAt(cell.X, cell.Y) == null)
                messages.Add($"{key} needs a type to be in the auto tiles of {name}");
            if (key != name && RegionAt(sheet, cell.X, cell.Y) is { } other && other.IntersectsWith(region))
                messages.Add($"The auto tiles of {name} overlap those of {key}");
        }
        return messages;
    }

    private static Rectangle? RegionAt(TilesetSheet sheet, int x, int y) =>
        sheet.AutoTilesAt(x, y) is { } size ? new Rectangle(location: new Point(x, y), size) : null;
}
