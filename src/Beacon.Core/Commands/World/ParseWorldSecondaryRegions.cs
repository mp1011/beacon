namespace Beacon.Core.Commands.World;

/// <summary>
/// Replaces the tile map's layers with one per Secondary Region file, back to front (equal Orders keep the files' order).
/// A layer sits at the region's top-left with the region's full size of tiles, so the region's own tiles are drawn where
/// they were painted. An axis that does not repeat draws the tiles once; one that does repeats them far past the region on
/// both sides. The tile sheet must be loaded. Call after <see cref="ParseWorld"/>, which clears the layers. Throws
/// <see cref="FormatException"/> naming the file for one that is broken, empty or on a missing sheet.
/// </summary>
public sealed class ParseWorldSecondaryRegions(TileMap tileMap, ReadSecondaryRegion read)
{
    /// <summary>How many tiles a repeating axis reaches either side of its region, at the least.</summary>
    public const int RepeatReach = 4096;

    /// <param name="files">The bytes of each <c>.secondary</c> file, by file name, in the order to use.</param>
    public void Execute(IEnumerable<KeyValuePair<string, byte[]>> files)
    {
        var built = files.Select(file => Build(name: file.Key, bytes: file.Value));
        tileMap.Layers = [.. built.OrderBy(layer => layer.Order)];
    }

    private TileLayer Build(string name, byte[] bytes)
    {
        try
        {
            var secondary = read.Execute(bytes);
            var bounds = secondary.Region.Bounds;
            var layer = secondary.Region.Layer!;
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                throw new FormatException("The region has no area.");
            }

            if (!tileMap.Sheets.ContainsKey(secondary.Sheet))
            {
                throw new FormatException($"The tile sheet '{secondary.Sheet}' is not loaded.");
            }

            var (originX, worldWidth) = Axis(start: bounds.X, size: bounds.Width, repeat: layer.RepeatX);
            var (originY, worldHeight) = Axis(start: bounds.Y, size: bounds.Height, repeat: layer.RepeatY);
            return new TileLayer(
                Order: layer.Order,
                ParallaxX: layer.ParallaxX,
                ParallaxY: layer.ParallaxY,
                Origin: new TileCoordinate(X: originX, Y: originY),
                WorldWidth: worldWidth,
                WorldHeight: worldHeight,
                Tiles: secondary.Tiles,
                Sheet: secondary.Sheet
            );
        }
        catch (FormatException exception)
        {
            throw new FormatException(
                message: $"{name} cannot be loaded. {exception.Message}",
                innerException: exception
            );
        }
    }

    /// <summary>The origin and size of one axis: the region alone, or whole copies of it reaching past it both ways.</summary>
    private static (int Origin, int Size) Axis(int start, int size, bool repeat)
    {
        if (!repeat)
        {
            return (start, size);
        }

        var copies = (RepeatReach + size - 1) / size;
        return (start - copies * size, (2 * copies + 1) * size);
    }
}
