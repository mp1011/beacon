namespace Beacon.WorldMapEditor.Models.Editing;

/// <summary>
/// The translation between the two kinds of tile slot (see <see cref="TileId"/>): the editor's, which pick a set from
/// <see cref="EditorState.TileSetNames"/> whatever a region lists, and a file's, which pick one from that region's own list.
/// </summary>
public static class TileSlots
{
    /// <summary>
    /// The sheet list a region file is written with, and how to turn a tile number of the editor into one of the file. The
    /// region's own sets come first, in order, then any other set the tiles use, so that no tile is lost.
    /// </summary>
    public static (List<string> Sheets, Func<int, int> ToFile) ForFile(
        IReadOnlyList<string> regionSets,
        IReadOnlyList<string> catalog,
        IEnumerable<int> numbers)
    {
        var sheets = regionSets.ToList();
        foreach (var number in numbers.Where(number => number != 0).Select(TileId.Slot).Distinct())
        {
            var name = number < catalog.Count
                ? catalog[number]
                : throw new InvalidOperationException($"A tile uses the tile set slot {number}, which is not in the catalog.");
            if (!sheets.Contains(name))
            {
                sheets.Add(name);
            }
        }

        var fileSlots = catalog.Select(name => sheets.IndexOf(name)).ToArray();
        return (
            sheets,
            ToFile: number => number == 0
                ? 0
                : TileId.Pack(slot: fileSlots[TileId.Slot(number)], cell: TileId.Cell(number))
        );
    }

    /// <summary>
    /// The editor's number for a tile number read from a file whose sheets are listed. Throws
    /// <see cref="FormatException"/> for a set that is not in the catalog.
    /// </summary>
    public static int ToCatalog(List<string> catalog, IReadOnlyList<string> fileSheets, int number)
    {
        if (number == 0)
        {
            return 0;
        }

        var name = fileSheets[TileId.Slot(number)];
        var slot = catalog.IndexOf(name);
        return slot < 0
            ? throw new FormatException($"The tile set '{name}' is not a tile set of the content folder.")
            : TileId.Pack(slot, cell: TileId.Cell(number));
    }

    /// <summary>Throws <see cref="FormatException"/> for a listed sheet that is not in the catalog; a null catalog allows any.</summary>
    public static void CheckListed(IReadOnlyList<string> sheets, IReadOnlyCollection<string>? catalog)
    {
        var missing = catalog is null ? null : sheets.FirstOrDefault(name => !catalog.Contains(name));
        if (missing is not null)
        {
            throw new FormatException($"The tile set '{missing}' is missing or is not a valid tile set.");
        }
    }
}
