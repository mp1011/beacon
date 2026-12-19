namespace Beacon.Core.Commands.World;

/// <summary>
/// Reads the bytes <see cref="WriteRegionTileMap"/> writes. Throws <see cref="FormatException"/> for another magic or
/// version, and for a file shorter or longer than its header says.
/// </summary>
public sealed class ReadRegionTileMap
{
    public TileRegion Execute(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var reader = new BinaryReader(stream);
        try
        {
            if (!reader.ReadBytes(4).AsSpan().SequenceEqual("BWRG"u8))
            {
                throw new FormatException("This is not a region tile map: it does not start with BWRG.");
            }

            var version = reader.ReadUInt16();
            if (version is not (1 or WriteRegionTileMap.Version))
            {
                throw new FormatException($"Region tile map version {version} is not supported.");
            }

            // Version 1 names one sheet; version 2 lists them.
            List<string> sheets = version == 1
                ? [Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadByte()))]
                : WriteRegionTileMap.ReadSheets(reader);
            var origin = new TileCoordinate(X: reader.ReadInt32(), Y: reader.ReadInt32());
            var width = reader.ReadUInt16();
            var height = reader.ReadUInt16();

            // Checked before the tiles are allocated, as a damaged header can ask for billions.
            if (stream.Length - stream.Position != 2L * width * height)
            {
                throw new FormatException($"The file does not hold exactly {width} x {height} tiles.");
            }

            var tiles = new int[width, height];
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    tiles[x, y] = reader.ReadUInt16();
                    WriteRegionTileMap.CheckTile(number: tiles[x, y], sheetCount: sheets.Count);
                }
            }

            return new TileRegion(origin, tiles, sheets);
        }
        catch (EndOfStreamException exception)
        {
            throw new FormatException(message: "The file ends inside its header.", innerException: exception);
        }
    }
}
