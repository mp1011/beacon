namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// The bytes of a <c>.region</c> file: the tiles of a rectangle of the world, little-endian. The layout is documented in
/// <c>agent_docs/deep_dives/world_map_editor.md</c>; <see cref="ReadRegionTileMap"/> reads it back.
/// </summary>
public sealed class WriteRegionTileMap
{
    /// <param name="tileAt">The tile id at a world x and y.</param>
    public byte[] Execute(Rectangle bounds, string sheet, Func<int, int, int> tileAt)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        var sheetName = Encoding.UTF8.GetBytes(sheet);

        writer.Write("BWRG"u8);
        writer.Write((ushort)1);
        writer.Write(checked((byte)sheetName.Length));
        writer.Write(sheetName);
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

        return stream.ToArray();
    }
}
