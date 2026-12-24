namespace Beacon.Core.Commands.World;

/// <summary>
/// Reads the bytes <see cref="WriteSecondaryRegion"/> writes, and the older versions. Throws
/// <see cref="FormatException"/> for another magic or version, a layer Order of 0, stored tiles outside the bounds or
/// more than <see cref="TileRegion.MaxSize"/> on a side, a masked tile outside the bounds, and a
/// file shorter or longer than its header says.
/// </summary>
public sealed class ReadSecondaryRegion
{
    public SecondaryRegionTiles Execute(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var reader = new BinaryReader(stream);
        try
        {
            if (!reader.ReadBytes(4).AsSpan().SequenceEqual(Encoding.ASCII.GetBytes(WriteSecondaryRegion.Magic)))
            {
                throw new FormatException(
                    $"This is not a secondary region: it does not start with {WriteSecondaryRegion.Magic}."
                );
            }

            var version = reader.ReadUInt16();
            if (version is < WriteSecondaryRegion.Version or > WriteSecondaryRegion.MaskListVersion)
            {
                throw new FormatException($"Secondary region version {version} is not supported.");
            }

            var name = Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadByte()));
            var order = reader.ReadInt32();
            var parallaxX = reader.ReadDouble();
            var parallaxY = reader.ReadDouble();
            var repeat = reader.ReadByte();
            var bounds = new Rectangle(
                x: reader.ReadInt32(),
                y: reader.ReadInt32(),
                width: reader.ReadUInt16(),
                height: reader.ReadUInt16()
            );
            List<string> sheets = version >= WriteSecondaryRegion.SheetsVersion
                ? WriteRegionTileMap.ReadSheets(reader)
                : [Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadByte()))];

            // Versions 1 and 2 tell by the version whether a mask follows; later ones say so.
            var hasMask = version switch
            {
                WriteSecondaryRegion.Version => false,
                WriteSecondaryRegion.MaskVersion => true,
                _ => reader.ReadByte() switch
                {
                    0 => false,
                    1 => true,
                    _ => throw new FormatException("The mask flag is not valid."),
                },
            };
            var stored = new Rectangle(
                x: reader.ReadInt32(),
                y: reader.ReadInt32(),
                width: reader.ReadUInt16(),
                height: reader.ReadUInt16()
            );

            if (order == 0 || repeat > 3 || double.IsNaN(parallaxX) || double.IsNaN(parallaxY))
            {
                throw new FormatException("The layer settings are not valid.");
            }

            var inside = stored.Width == 0 || stored.Height == 0
                ? stored.Width == 0 && stored.Height == 0
                : bounds.Contains(stored);
            if (!inside)
            {
                throw new FormatException("The stored tiles are not inside the region's bounds.");
            }

            if (stored.Width > TileRegion.MaxSize || stored.Height > TileRegion.MaxSize)
            {
                throw new FormatException(
                    $"The stored tiles are {stored.Width}x{stored.Height}, more than {TileRegion.MaxSize} on a side."
                );
            }

            // Lengths are checked before anything is allocated, as a damaged header can ask for billions.
            var listsMask = version >= WriteSecondaryRegion.MaskListVersion;
            var bitmapBytes = hasMask && !listsMask ? ((long)bounds.Width * bounds.Height + 7) / 8 : 0;
            var rest = stream.Length - stream.Position - 2L * stored.Width * stored.Height;
            if (hasMask && listsMask ? rest < 4 : rest != bitmapBytes)
            {
                throw new FormatException($"The file does not hold exactly {stored.Width} x {stored.Height} tiles.");
            }

            var tiles = new int[stored.Width, stored.Height];
            for (var y = 0; y < stored.Height; y++)
            {
                for (var x = 0; x < stored.Width; x++)
                {
                    var number = (int)reader.ReadUInt16();
                    WriteRegionTileMap.CheckTile(number, sheetCount: sheets.Count);
                    tiles[x, y] = number;
                }
            }

            var mask = !hasMask
                ? null
                : listsMask
                    ? ReadMaskList(reader, bounds)
                    : ReadMaskBitmap(reader, bounds, length: (int)bitmapBytes);

            var layer = new SecondaryLayer(
                Order: order,
                ParallaxX: parallaxX,
                ParallaxY: parallaxY,
                RepeatX: (repeat & 1) != 0,
                RepeatY: (repeat & 2) != 0
            );
            return new SecondaryRegionTiles(
                Region: new WorldRegion(name, bounds, layer, TileSets: sheets),
                Sheets: sheets,
                TileOrigin: new TileCoordinate(X: stored.X, Y: stored.Y),
                Tiles: tiles,
                Mask: mask
            );
        }
        catch (EndOfStreamException exception)
        {
            throw new FormatException(message: "The file ends inside its header.", innerException: exception);
        }
    }

    private static HashSet<TileCoordinate> ReadMaskList(BinaryReader reader, Rectangle bounds)
    {
        var count = reader.ReadInt32();
        var left = reader.BaseStream.Length - reader.BaseStream.Position;
        if (count < 0 || left != 4L * count)
        {
            throw new FormatException("The file does not hold exactly the masked tiles it counts.");
        }

        var mask = new HashSet<TileCoordinate>(count);
        for (var i = 0; i < count; i++)
        {
            var x = reader.ReadUInt16();
            var y = reader.ReadUInt16();
            if (x >= bounds.Width || y >= bounds.Height)
            {
                throw new FormatException("A masked tile is outside the region's bounds.");
            }

            mask.Add(new TileCoordinate(X: bounds.X + x, Y: bounds.Y + y));
        }

        return mask;
    }

    /// <summary>The mask of versions 2 and 3: one bit per tile of the bounds, row by row, low bit first.</summary>
    private static HashSet<TileCoordinate> ReadMaskBitmap(BinaryReader reader, Rectangle bounds, int length)
    {
        var packed = reader.ReadBytes(length);
        var mask = new HashSet<TileCoordinate>();
        for (var y = 0; y < bounds.Height; y++)
        {
            for (var x = 0; x < bounds.Width; x++)
            {
                var bit = y * bounds.Width + x;
                if ((packed[bit / 8] & (1 << (bit % 8))) != 0)
                {
                    mask.Add(new TileCoordinate(X: bounds.X + x, Y: bounds.Y + y));
                }
            }
        }

        return mask;
    }
}
