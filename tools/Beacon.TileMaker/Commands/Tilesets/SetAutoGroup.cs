namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class SetAutoGroup
{
    /// <summary>Sets a cell's auto group; a blank one removes the field. The cell needs a type first.</summary>
    public void Execute(TilesetSheet sheet, int x, int y, string group)
    {
        if (sheet.MetadataAt(x, y) is not { } entry) throw new InvalidOperationException("The tile needs a type first");
        var name = group.Trim();
        if (name.Length > 0) entry["auto_group"] = JsonValue.Create(name);
        else entry.Remove("auto_group");
    }
}
