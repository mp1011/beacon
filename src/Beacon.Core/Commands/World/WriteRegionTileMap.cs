namespace Beacon.Core.Commands.World;

/// <summary>
/// The bytes of a <c>.region</c> file: the tiles and enemies of a rectangle of the world, little-endian. The layout is documented in
/// <c>agent_docs/deep_dives/world_map_editor.md</c>; <see cref="ReadRegionTileMap"/> reads it back.
/// </summary>
public sealed class WriteRegionTileMap
{
    /// <summary>The version this writes: version 2, a list of tile sheet names where version 1 had one, then the enemies.</summary>
    public const ushort Version = 3;

    /// <param name="sheets">The tile sheets the slots of the tile numbers pick, in order; at least one.</param>
    /// <param name="tileAt">The tile number (see <see cref="TileId"/>) at a world x and y.</param>
    /// <param name="enemies">The enemies, by world tile, each in the bounds; none if null.</param>
    public byte[] Execute(
        Rectangle bounds,
        IReadOnlyList<string> sheets,
        Func<int, int, int> tileAt,
        IReadOnlyList<EnemySpawn>? enemies = null)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);

        writer.Write("BWRG"u8);
        writer.Write(Version);
        WriteSheets(writer, sheets);
        writer.Write(bounds.X);
        writer.Write(bounds.Y);
        writer.Write(checked((ushort)bounds.Width));
        writer.Write(checked((ushort)bounds.Height));
        for (var y = bounds.Top; y < bounds.Bottom; y++)
        {
            for (var x = bounds.Left; x < bounds.Right; x++)
            {
                writer.Write(checked((ushort)tileAt(arg1: x, arg2: y)));
            }
        }

        WriteEnemies(writer, bounds, enemies: enemies ?? []);
        return stream.ToArray();
    }

    /// <summary>A u16 count, then each enemy as its type's name (u8 length and UTF-8 bytes) and u16 x and y from the origin.</summary>
    private static void WriteEnemies(BinaryWriter writer, Rectangle bounds, IReadOnlyList<EnemySpawn> enemies)
    {
        writer.Write(checked((ushort)enemies.Count));
        foreach (var (type, tile) in enemies)
        {
            if (!bounds.Contains(x: tile.X, y: tile.Y))
            {
                throw new ArgumentException($"The enemy '{type}' at {tile.X}, {tile.Y} is outside the region.");
            }

            WriteName(writer, name: type);
            writer.Write((ushort)(tile.X - bounds.X));
            writer.Write((ushort)(tile.Y - bounds.Y));
        }
    }

    private static void WriteName(BinaryWriter writer, string name)
    {
        var bytes = Encoding.UTF8.GetBytes(name);
        writer.Write(checked((byte)bytes.Length));
        writer.Write(bytes);
    }

    /// <summary>A u8 count, then each name as a u8 length and UTF-8 bytes. Shared with <see cref="WriteSecondaryRegion"/>.</summary>
    internal static void WriteSheets(BinaryWriter writer, IReadOnlyList<string> sheets)
    {
        writer.Write(checked((byte)sheets.Count));
        foreach (var sheet in sheets)
        {
            WriteName(writer, name: sheet);
        }
    }

    /// <summary>
    /// Reads the names <see cref="WriteSheets"/> wrote; throws <see cref="FormatException"/> for none or a repeated one.
    /// </summary>
    internal static List<string> ReadSheets(BinaryReader reader)
    {
        var count = reader.ReadByte();
        var sheets = new List<string>();
        for (var i = 0; i < count; i++)
        {
            sheets.Add(Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadByte())));
        }

        if (count is 0 or > TileId.MaxSlots || sheets.Distinct().Count() != count)
        {
            throw new FormatException($"The list of tile sheets must hold 1 to {TileId.MaxSlots} different names.");
        }

        return sheets;
    }

    /// <summary>Throws <see cref="FormatException"/> for a tile number whose slot is not in the list or that is empty in a later slot.</summary>
    internal static void CheckTile(int number, int sheetCount)
    {
        if (number != 0 && (TileId.Slot(number) >= sheetCount || (TileId.Slot(number) > 0 && TileId.Cell(number) == 0)))
        {
            throw new FormatException($"Tile number {number} does not belong to the file's {sheetCount} tile sheets.");
        }
    }
}
