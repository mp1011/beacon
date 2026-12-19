namespace Beacon.Core.Commands.World;

/// <summary>
/// The bytes of a <c>.secondary</c> file: a Secondary Region's name, layer settings and bounds, and its tiles trimmed to
/// the smallest rectangle holding the non-empty ones, little-endian, and, only when any tile is masked, its mask. The layout is documented in
/// <c>agent_docs/deep_dives/world_map_editor.md</c>; <see cref="ReadSecondaryRegion"/> reads it back.
/// </summary>
public sealed class WriteSecondaryRegion
{
    public const string Magic = "BWSR";

    /// <summary>The version of an old file without a mask; <see cref="MaskVersion"/> adds the mask after the tiles. Both name one sheet.</summary>
    public const ushort Version = 1;

    public const ushort MaskVersion = 2;

    /// <summary>The version this writes: a list of sheet names, then a byte saying whether a mask follows the tiles.</summary>
    public const ushort SheetsVersion = 3;

    /// <param name="region">A region with a <see cref="WorldRegion.Layer"/>.</param>
    /// <param name="sheets">The tile sheets the slots of the tile numbers pick, in order; at least one.</param>
    /// <param name="tileAt">The tile number (see <see cref="TileId"/>) at a world x and y inside the region's bounds.</param>
    /// <param name="maskAt">Whether the tile at a world x and y is masked; null for no mask.</param>
    public byte[] Execute(
        WorldRegion region,
        IReadOnlyList<string> sheets,
        Func<int, int, int> tileAt,
        Func<int, int, bool>? maskAt = null)
    {
        var layer = region.Layer ?? throw new ArgumentException(
            message: "A Secondary Region needs a layer.",
            paramName: nameof(region)
        );
        var bounds = region.Bounds;
        var stored = Trim(bounds, tileAt);
        var mask = maskAt is null ? null : PackMask(bounds, maskAt);

        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        var name = Encoding.UTF8.GetBytes(region.Name);

        writer.Write(Encoding.ASCII.GetBytes(Magic));
        writer.Write(SheetsVersion);
        writer.Write(checked((byte)name.Length));
        writer.Write(name);
        writer.Write(layer.Order);
        writer.Write(layer.ParallaxX);
        writer.Write(layer.ParallaxY);
        writer.Write((byte)((layer.RepeatX ? 1 : 0) | (layer.RepeatY ? 2 : 0)));
        writer.Write(bounds.X);
        writer.Write(bounds.Y);
        writer.Write(checked((ushort)bounds.Width));
        writer.Write(checked((ushort)bounds.Height));
        WriteRegionTileMap.WriteSheets(writer, sheets);
        writer.Write((byte)(mask is null ? 0 : 1));
        writer.Write(stored.X);
        writer.Write(stored.Y);
        writer.Write(checked((ushort)stored.Width));
        writer.Write(checked((ushort)stored.Height));
        for (var y = stored.Top; y < stored.Bottom; y++)
        {
            for (var x = stored.Left; x < stored.Right; x++)
            {
                writer.Write(checked((ushort)tileAt(arg1: x, arg2: y)));
            }
        }

        if (mask is not null)
        {
            writer.Write(mask);
        }

        return stream.ToArray();
    }

    /// <summary>The mask over the bounds, one bit per tile, row by row, low bit first; null if no tile is masked.</summary>
    private static byte[]? PackMask(Rectangle bounds, Func<int, int, bool> maskAt)
    {
        var packed = new byte[(bounds.Width * bounds.Height + 7) / 8];
        var any = false;
        for (var y = 0; y < bounds.Height; y++)
        {
            for (var x = 0; x < bounds.Width; x++)
            {
                if (maskAt(arg1: bounds.X + x, arg2: bounds.Y + y))
                {
                    var bit = y * bounds.Width + x;
                    packed[bit / 8] |= (byte)(1 << (bit % 8));
                    any = true;
                }
            }
        }

        return any ? packed : null;
    }

    /// <summary>The smallest rectangle holding every non-empty tile; zero-sized, at the bounds' corner, if none.</summary>
    public static Rectangle Trim(Rectangle bounds, Func<int, int, int> tileAt)
    {
        int left = int.MaxValue, top = int.MaxValue, right = int.MinValue, bottom = int.MinValue;
        for (var y = bounds.Top; y < bounds.Bottom; y++)
        {
            for (var x = bounds.Left; x < bounds.Right; x++)
            {
                if (tileAt(arg1: x, arg2: y) != 0)
                {
                    left = Math.Min(left, x);
                    top = Math.Min(top, y);
                    right = Math.Max(right, x);
                    bottom = Math.Max(bottom, y);
                }
            }
        }

        return left == int.MaxValue
            ? new Rectangle(x: bounds.X, y: bounds.Y, width: 0, height: 0)
            : new Rectangle(x: left, y: top, width: right - left + 1, height: bottom - top + 1);
    }
}
