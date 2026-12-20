namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class ValidateAutoTileFields
{
    /// <summary>
    /// Checks the auto tile fields typed for a cell, returning one message per problem and none when they are fine.
    /// A cell with no type accepts no auto tile rules, and a side may only name cells the sheet has.
    /// </summary>
    public IReadOnlyList<string> Execute(TilesetSheet sheet, int x, int y, string group, IReadOnlyDictionary<AutoSide, string> sides)
    {
        var messages = new List<string>();
        var hasRules = group.Trim().Length > 0 || sides.Values.Any(text => Names(text).Any());
        if (sheet.MetadataAt(x, y) == null)
        {
            if (hasRules) messages.Add($"{TilesetSheet.TileKey(x, y)} needs a type before it can have auto tile rules");
            return messages;
        }
        foreach (var (side, text) in sides)
        {
            foreach (var name in Names(text).Where(name => !sheet.HasCell(name)).Distinct())
                messages.Add($"Auto {side}: {name} is not a cell of this sheet");
        }
        return messages;
    }

    private static IEnumerable<string> Names(string text) =>
        text.Split(',').Select(name => name.Trim().ToUpperInvariant()).Where(name => name.Length > 0);
}
