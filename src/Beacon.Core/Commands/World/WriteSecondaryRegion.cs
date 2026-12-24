namespace Beacon.Core.Commands.World;

/// <summary>
/// The bytes of a <c>.secondary</c> file: a Secondary Region's name, layer settings and bounds, the smallest rectangle
/// holding its painted tiles (at most <see cref="TileRegion.MaxSize"/> on a side), little-endian, and, only when any tile
/// is masked, the masked tiles. Its size follows what is painted, not the size of the bounds. The layout is documented in
/// <c>agent_docs/deep_dives/world_map_editor.md</c>; <see cref="ReadSecondaryRegion"/> reads it back.
/// </summary>
public sealed class WriteSecondaryRegion
{
    public const string Magic = "BWSR";

    /// <summary>The version of an old file without a mask; <see cref="MaskVersion"/> adds the mask after the tiles. Both name one sheet.</summary>
    public const ushort Version = 1;

    public const ushort MaskVersion = 2;

    /// <summary>A list of sheet names, then a byte saying whether a mask follows the tiles. Its mask, like that of version 2, is one bit per tile of the bounds.</summary>
    public const ushort SheetsVersion = 3;

    /// <summary>The version this writes: like <see cref="SheetsVersion"/>, but the mask lists the masked tiles.</summary>
    public const ushort MaskListVersion = 4;

    /// <param name="region">A region with a <see cref="WorldRegion.Layer"/>.</param>
    /// <param name="sheets">The tile sheets the slots of the tile numbers pick, in order; at least one.</param>
    /// <param name="tiles">The tile numbers (see <see cref="TileId"/>) by world tile. Empty ones and those outside the bounds are left out.</param>
    /// <param name="mask">The masked world tiles, or null. Those outside the bounds are left out.</param>
    public byte[] Execute(
        WorldRegion region,
        IReadOnlyList<string> sheets,
        IReadOnlyDictionary<TileCoordinate, int> tiles,
        IReadOnlySet<TileCoordinate>? mask = null)
    {
        var layer = region.Layer ?? throw new ArgumentException(
            message: "A Secondary Region needs a layer.",
            paramName: nameof(region)
        );
        var bounds = region.Bounds;
        bool Inside(TileCoordinate tile) => bounds.Contains(x: tile.X, y: tile.Y);
        var stored = Enclose(tiles.Where(tile => tile.Value != 0).Select(tile => tile.Key).Where(Inside));
        if (stored.Width > TileRegion.MaxSize || stored.Height > TileRegion.MaxSize)
        {
            throw new ArgumentException(
                message: $"The tiles of '{region.Name}' span {stored.Width}x{stored.Height}, more than {TileRegion.MaxSize} on a side.",
                paramName: nameof(tiles)
            );
        }

        if (stored.IsEmpty)
        {
            stored.Location = bounds.Location;
        }

        // Ordered, so that saving an unchanged region writes the same bytes.
        var masked = (mask ?? Enumerable.Empty<TileCoordinate>())
            .Where(Inside)
            .OrderBy(tile => tile.Y)
            .ThenBy(tile => tile.X)
            .ToList();

        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        var name = Encoding.UTF8.GetBytes(region.Name);

        writer.Write(Encoding.ASCII.GetBytes(Magic));
        writer.Write(MaskListVersion);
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
        writer.Write((byte)(masked.Count == 0 ? 0 : 1));
        writer.Write(stored.X);
        writer.Write(stored.Y);
        writer.Write(checked((ushort)stored.Width));
        writer.Write(checked((ushort)stored.Height));
        for (var y = stored.Top; y < stored.Bottom; y++)
        {
            for (var x = stored.Left; x < stored.Right; x++)
            {
                writer.Write(checked((ushort)tiles.GetValueOrDefault(new TileCoordinate(X: x, Y: y))));
            }
        }

        if (masked.Count > 0)
        {
            writer.Write(masked.Count);
            foreach (var tile in masked)
            {
                writer.Write(checked((ushort)(tile.X - bounds.X)));
                writer.Write(checked((ushort)(tile.Y - bounds.Y)));
            }
        }

        return stream.ToArray();
    }

    /// <summary>The smallest rectangle holding the tiles; all zero if there are none.</summary>
    public static Rectangle Enclose(IEnumerable<TileCoordinate> tiles)
    {
        int left = int.MaxValue, top = int.MaxValue, right = int.MinValue, bottom = int.MinValue;
        foreach (var tile in tiles)
        {
            left = Math.Min(left, tile.X);
            top = Math.Min(top, tile.Y);
            right = Math.Max(right, tile.X);
            bottom = Math.Max(bottom, tile.Y);
        }

        return left == int.MaxValue
            ? Rectangle.Empty
            : new Rectangle(x: left, y: top, width: right - left + 1, height: bottom - top + 1);
    }
}
