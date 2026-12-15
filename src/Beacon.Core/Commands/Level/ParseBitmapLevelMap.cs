namespace Beacon.Core.Commands.Level;

/// <summary>
/// Replaces the tile map with a level drawn as a 16 colour (4 bits per pixel, uncompressed) Windows bitmap: one pixel
/// per tile. (128,0,0) is the wall tile AH of the <c>tiles</c> sheet, (0,0,0) is empty and exactly one (0,128,0) pixel
/// marks the player spawn. At most one (0,0,128) pixel marks the NPC spawn; without it the NPC spawns with the player.
/// At most one (0,128,128) pixel marks the JawBat spawn, likewise defaulting to the player's.
/// Any number of (128,128,0) pixels mark active Beacons and (64,64,0) pixels inactive ones, each on an empty tile;
/// without any the level has no Beacon and is dark. Outside the
/// bitmap is solid. The map is left with no layers.
/// </summary>
public sealed class ParseBitmapLevelMap(
    TileMap tileMap,
    SplitIntoTileRegions splitIntoTileRegions,
    PlaceTileRegions placeTileRegions)
{
    private const int FileHeaderSize = 14;
    private const int MinInfoHeaderSize = 40;
    private const int BitsPerPixel = 4;
    private const int MaxColours = 1 << BitsPerPixel;
    private const int PaletteEntrySize = 4;

    private const int Empty = 0x000000;
    private const int PlayerStart = 0x008000;
    private const int NpcStart = 0x000080;
    private const int JawBatStart = 0x008080;
    private const int ActiveBeacon = 0x808000;
    private const int InactiveBeacon = 0x404000;

    /// <summary>The colours that draw a tile, and the tile sheet id each one stands for.</summary>
    private static readonly Dictionary<int, int> TileIds = new() { [0x800000] = TileSheet.WallTile };

    public void Execute(byte[] bitmap)
    {
        if (bitmap.Length < FileHeaderSize + MinInfoHeaderSize || bitmap[0] != 'B' || bitmap[1] != 'M')
        {
            throw new FormatException("The level map is not a Windows bitmap.");
        }

        var pixelOffset = ReadInt32(bytes: bitmap, offset: 10);
        var infoHeaderSize = ReadInt32(bytes: bitmap, offset: 14);
        var width = ReadInt32(bytes: bitmap, offset: 18);
        var signedHeight = ReadInt32(bytes: bitmap, offset: 22);
        var bitsPerPixel = BinaryPrimitives.ReadInt16LittleEndian(bitmap.AsSpan(28));
        var compression = ReadInt32(bytes: bitmap, offset: 30);
        var coloursUsed = ReadInt32(bytes: bitmap, offset: 46);

        if (infoHeaderSize < MinInfoHeaderSize || bitsPerPixel != BitsPerPixel || compression != 0)
        {
            throw new FormatException("The level map must be an uncompressed 16 colour bitmap.");
        }

        // A positive height stores the bottom row first.
        var bottomUp = signedHeight > 0;
        var height = Math.Abs((long)signedHeight);
        var colourCount = coloursUsed == 0 ? MaxColours : coloursUsed;
        var paletteOffset = (long)FileHeaderSize + infoHeaderSize;
        var stride = ((long)width * BitsPerPixel + 31) / 32 * 4;

        if (width <= 0 || height == 0 || colourCount is < 0 or > MaxColours
            || paletteOffset + colourCount * PaletteEntrySize > pixelOffset
            || pixelOffset > bitmap.Length || height > (bitmap.Length - pixelOffset) / stride)
        {
            throw new FormatException("The level map bitmap is truncated or has an invalid header.");
        }

        // Palette entries are stored blue, green, red, reserved: as an integer, 0x__RRGGBB.
        var palette = new int[colourCount];
        for (var i = 0; i < colourCount; i++)
        {
            palette[i] = ReadInt32(bytes: bitmap, offset: (int)paletteOffset + i * PaletteEntrySize) & 0xFFFFFF;
        }

        var grid = new int[width, height];
        TileCoordinate? spawn = null;
        TileCoordinate? npcSpawn = null;
        TileCoordinate? jawBatSpawn = null;
        var beacons = new List<LevelBeacon>();

        for (var y = 0; y < height; y++)
        {
            var row = pixelOffset + (int)((bottomUp ? height - 1 - y : y) * stride);

            for (var x = 0; x < width; x++)
            {
                // The left pixel of each pair is in the high half of the byte.
                var pair = bitmap[row + x / 2];
                var index = x % 2 == 0 ? pair >> BitsPerPixel : pair & (MaxColours - 1);
                var colour = index < palette.Length ? palette[index] : -1;

                switch (colour)
                {
                    case Empty:
                        break;
                    case var _ when TileIds.TryGetValue(key: colour, value: out var id):
                        grid[x, y] = id;
                        break;
                    case PlayerStart when spawn is null:
                        spawn = new TileCoordinate(x, y);
                        break;
                    case NpcStart when npcSpawn is null:
                        npcSpawn = new TileCoordinate(x, y);
                        break;
                    case JawBatStart when jawBatSpawn is null:
                        jawBatSpawn = new TileCoordinate(x, y);
                        break;
                    case ActiveBeacon:
                        beacons.Add(new LevelBeacon(new TileCoordinate(x, y), active: true));
                        break;
                    case InactiveBeacon:
                        beacons.Add(new LevelBeacon(new TileCoordinate(x, y), active: false));
                        break;
                    default:
                        var found = colour < 0 ? $"palette index {index}" : $"colour #{colour:X6}";
                        throw new FormatException($"Unexpected {found} at row {y + 1}, column {x + 1} of the level map.");
                }
            }
        }

        var spawnTile = spawn ?? throw new FormatException("The level map has no player start pixel.");
        placeTileRegions.Execute(splitIntoTileRegions.Execute(grid));
        tileMap.Spawn = spawnTile;
        tileMap.NpcSpawn = npcSpawn ?? tileMap.Spawn;
        tileMap.JawBatSpawn = jawBatSpawn ?? tileMap.Spawn;
        tileMap.Beacons = beacons;
        tileMap.Layers = [];
    }

    private static int ReadInt32(byte[] bytes, int offset) =>
        BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(offset));
}
