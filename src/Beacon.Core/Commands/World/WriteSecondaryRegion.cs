namespace Beacon.Core.Commands.World;

/// <summary>
/// The bytes of a <c>.secondary</c> file: a Secondary Region's name, layer settings and bounds, and its tiles trimmed to
/// the smallest rectangle holding the non-empty ones, little-endian. The layout is documented in
/// <c>agent_docs/deep_dives/world_map_editor.md</c>; <see cref="ReadSecondaryRegion"/> reads it back.
/// </summary>
public sealed class WriteSecondaryRegion
{
    public const string Magic = "BWSR";
    public const ushort Version = 1;

    /// <param name="region">A region with a <see cref="WorldRegion.Layer"/>.</param>
    /// <param name="tileAt">The tile id at a world x and y inside the region's bounds.</param>
    public byte[] Execute(WorldRegion region, string sheet, Func<int, int, int> tileAt)
    {
        var layer = region.Layer ?? throw new ArgumentException(
            message: "A Secondary Region needs a layer.",
            paramName: nameof(region)
        );
        var bounds = region.Bounds;
        var stored = Trim(bounds, tileAt);

        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        var name = Encoding.UTF8.GetBytes(region.Name);
        var sheetName = Encoding.UTF8.GetBytes(sheet);

        writer.Write(Encoding.ASCII.GetBytes(Magic));
        writer.Write(Version);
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
        writer.Write(checked((byte)sheetName.Length));
        writer.Write(sheetName);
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

        return stream.ToArray();
    }

    /// <summary>The smallest rectangle holding every non-empty tile; zero-sized, at the bounds' corner, if none.</summary>
    private static Rectangle Trim(Rectangle bounds, Func<int, int, int> tileAt)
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
