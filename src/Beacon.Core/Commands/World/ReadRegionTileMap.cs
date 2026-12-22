namespace Beacon.Core.Commands.World;

/// <summary>
/// Reads the bytes <see cref="WriteRegionTileMap"/> writes. Throws <see cref="FormatException"/> for another magic or
/// version, for a file shorter or longer than its header and enemy count say, and for an enemy outside the region.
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
            if (version is not (1 or 2 or WriteRegionTileMap.Version))
            {
                throw new FormatException($"Region tile map version {version} is not supported.");
            }

            // Version 1 names one sheet; later ones list them.
            List<string> sheets = version == 1
                ? [Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadByte()))]
                : WriteRegionTileMap.ReadSheets(reader);
            var origin = new TileCoordinate(X: reader.ReadInt32(), Y: reader.ReadInt32());
            var width = reader.ReadUInt16();
            var height = reader.ReadUInt16();

            // Checked before the tiles are allocated, as a damaged header can ask for billions.
            var hasEnemies = version > 2;
            var afterTiles = stream.Length - stream.Position - 2L * width * height;
            if (hasEnemies ? afterTiles < 0 : afterTiles != 0)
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

            var enemies = hasEnemies ? ReadEnemies(reader, origin, width, height) : [];
            if (stream.Position != stream.Length)
            {
                throw new FormatException("The file goes on after its last enemy.");
            }

            return new TileRegion(origin, tiles, sheets) { Enemies = enemies };
        }
        catch (EndOfStreamException exception)
        {
            throw new FormatException(message: "The file ends too early.", innerException: exception);
        }
    }

    private static List<EnemySpawn> ReadEnemies(BinaryReader reader, TileCoordinate origin, int width, int height)
    {
        var count = reader.ReadUInt16();
        var enemies = new List<EnemySpawn>();
        for (var i = 0; i < count; i++)
        {
            var type = Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadByte()));
            var x = reader.ReadUInt16();
            var y = reader.ReadUInt16();
            if (x >= width || y >= height)
            {
                throw new FormatException($"The enemy '{type}' is outside the region, {x} right and {y} down of its corner.");
            }

            enemies.Add(new EnemySpawn(type, Tile: new TileCoordinate(X: origin.X + x, Y: origin.Y + y)));
        }

        return enemies;
    }
}
