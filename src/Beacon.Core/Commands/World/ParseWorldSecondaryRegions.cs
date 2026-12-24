namespace Beacon.Core.Commands.World;

/// <summary>
/// Replaces the tile map's layers with one per Secondary Region file, back to front (equal Orders keep the files' order).
/// The region's Tile Bounds (the smallest rectangle holding its painted tiles) are a pattern. An axis that repeats fills
/// the Region Bounds with copies of the pattern, in phase with where it was painted and cut at the region's edge; one that
/// does not draws it once where it was painted. The layer is anchored at the region's top-left, so it lines up with the
/// Main Layer when the camera is there, and parallax moves it from that point. A region with no painted tiles makes no
/// layer. The tile sheet must be loaded. Call after <see cref="ParseWorld"/>, which clears the layers. Throws
/// <see cref="FormatException"/> naming the file for one that is broken, has no area or is on a missing sheet.
/// </summary>
public sealed class ParseWorldSecondaryRegions(TileMap tileMap, ReadSecondaryRegion read)
{
    /// <param name="files">The bytes of each <c>.secondary</c> file, by file name, in the order to use.</param>
    public void Execute(IEnumerable<KeyValuePair<string, byte[]>> files)
    {
        var built = files.Select(file => Build(name: file.Key, bytes: file.Value)).OfType<TileLayer>();
        tileMap.Layers = [.. built.OrderBy(layer => layer.Order)];
    }

    private TileLayer? Build(string name, byte[] bytes)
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

            // A listed sheet is needed only when a tile uses it.
            foreach (var number in secondary.Tiles)
            {
                if (number != 0 && !tileMap.Sheets.ContainsKey(secondary.Sheets[TileId.Slot(number)]))
                {
                    throw new FormatException($"The tile sheet '{secondary.Sheets[TileId.Slot(number)]}' is not loaded.");
                }
            }

            var origin = secondary.TileOrigin;
            var painted = WriteSecondaryRegion.Enclose(
                from column in Enumerable.Range(start: 0, count: secondary.Tiles.GetLength(0))
                from row in Enumerable.Range(start: 0, count: secondary.Tiles.GetLength(1))
                where secondary.Tiles[column, row] != 0
                select new TileCoordinate(X: origin.X + column, Y: origin.Y + row)
            );
            if (painted.Width == 0)
            {
                return null;
            }

            var x = Axis(
                start: bounds.X,
                size: bounds.Width,
                tileStart: painted.X - bounds.X,
                tileSize: painted.Width,
                repeat: layer.RepeatX
            );
            var y = Axis(
                start: bounds.Y,
                size: bounds.Height,
                tileStart: painted.Y - bounds.Y,
                tileSize: painted.Height,
                repeat: layer.RepeatY
            );
            var tiles = new int[x.Source.Length, y.Source.Length];
            for (var row = 0; row < y.Source.Length; row++)
            {
                for (var column = 0; column < x.Source.Length; column++)
                {
                    // The sources count from the region's corner, the stored tiles from their origin.
                    var storedX = bounds.X + x.Source[column] - origin.X;
                    var storedY = bounds.Y + y.Source[row] - origin.Y;
                    tiles[column, row] = storedX >= 0 && storedX < secondary.Tiles.GetLength(0)
                        && storedY >= 0 && storedY < secondary.Tiles.GetLength(1)
                            ? secondary.Tiles[storedX, storedY]
                            : 0;
                }
            }

            return new TileLayer(
                Order: layer.Order,
                ParallaxX: layer.ParallaxX,
                ParallaxY: layer.ParallaxY,
                Origin: new TileCoordinate(X: x.Origin, Y: y.Origin),
                WorldWidth: x.Size,
                WorldHeight: y.Size,
                Tiles: tiles,
                Sheet: secondary.Sheets[0],
                Sheets: secondary.Sheets,
                Anchor: new TileCoordinate(X: bounds.X, Y: bounds.Y),
                // A region without a stored mask still hides everything outside its bounds.
                Mask: new LayerMask(Extent: bounds, Hidden: secondary.Mask ?? new HashSet<TileCoordinate>())
            );
        }
        catch (FormatException exception)
        {
            var message = $"{name} cannot be loaded. {exception.Message}";
            throw new FormatException(message, innerException: exception);
        }
    }

    /// <summary>
    /// One axis of the layer: its origin and size in world tiles, and for each of the layer's tiles along it (the
    /// pattern's size) the region tile it takes. A repeating axis starts at the region's edge and turns the pattern to
    /// keep its phase; one that does not starts where the pattern was painted.
    /// </summary>
    private static (int Origin, int Size, int[] Source) Axis(int start, int size, int tileStart, int tileSize, bool repeat) =>
        repeat
            ? (
                start,
                size,
                Source: [.. Enumerable.Range(start: 0, count: tileSize)
                    .Select(column => tileStart + (column - tileStart % tileSize + tileSize) % tileSize)]
            )
            : (
                start + tileStart,
                tileSize,
                Source: [.. Enumerable.Range(start: tileStart, count: tileSize)]
            );
}
