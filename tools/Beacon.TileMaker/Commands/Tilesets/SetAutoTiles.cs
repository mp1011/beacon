namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class SetAutoTiles
{
    /// <summary>
    /// Sets the cells auto tiling may place on a side of this one, in capitals and without blanks or repeats; with none left
    /// the field is removed. The cell needs a type first.
    /// </summary>
    public void Execute(TilesetSheet sheet, int x, int y, AutoSide side, IEnumerable<string> names)
    {
        if (sheet.MetadataAt(x, y) is not { } entry) throw new InvalidOperationException("The tile needs a type first");
        var list = new JsonArray();
        var cells = names.Select(name => name.Trim().ToUpperInvariant()).Where(name => name.Length > 0);
        foreach (var name in cells.Distinct()) list.Add(name);
        if (list.Count > 0) entry[TilesetSheet.AutoKey(side)] = list;
        else entry.Remove(TilesetSheet.AutoKey(side));
    }
}
