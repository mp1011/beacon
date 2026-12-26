namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// The slanted tiles of the main regions whose line breaks off at a side, which the game refuses to load (<see cref="IsSlantBroken"/>).
/// As in the game, outside the main regions is solid.
/// </summary>
public sealed class FindBrokenWorldSlants(IsSlantBroken isSlantBroken)
{
    public IReadOnlyList<TileCoordinate> Execute(EditorState state)
    {
        var broken = new List<TileCoordinate>();
        if (state.World is not { } world
            || !state.TileSetNames.Any(name => state.TileSheetOf(name) is { Slants.Count: > 0 }))
        {
            return broken;
        }

        var shapes = new Dictionary<int, TileShape>();
        TileShape ShapeOf(int number)
        {
            if (!shapes.TryGetValue(key: number, value: out var shape))
            {
                shapes[number] = shape = FindShape(state, number);
            }

            return shape;
        }

        // The neighbour may be in another region, in none, or in the part of a region outside the generated world.
        TileShape ShapeAt(int x, int y) =>
            !state.Regions.Any(region => region.Bounds.Contains(x, y)) ? new TileShape(TileType.Solid)
            : IsInWorld(world, x, y) ? ShapeOf(world.At(x, y))
            : new TileShape(TileType.Empty);

        foreach (var bounds in state.Regions.Select(region => region.Bounds))
        {
            for (var y = Math.Max(bounds.Top, world.TopY); y < Math.Min(bounds.Bottom, world.BottomY); y++)
            {
                for (var x = Math.Max(bounds.Left, 0); x < Math.Min(bounds.Right, world.Width); x++)
                {
                    var tile = ShapeOf(world.At(x, y));
                    if (tile.Type.IsSlanted
                        && isSlantBroken.Execute(tile, left: ShapeAt(x: x - 1, y), right: ShapeAt(x: x + 1, y)))
                    {
                        broken.Add(new TileCoordinate(x, y));
                    }
                }
            }
        }

        return broken;
    }

    private static bool IsInWorld(WorldTiles world, int x, int y) =>
        x >= 0 && x < world.Width && y >= world.TopY && y < world.BottomY;

    /// <summary>The shape of a tile number, from its own set's description; empty when nothing describes it.</summary>
    private static TileShape FindShape(EditorState state, int number)
    {
        var slot = TileId.Slot(number);
        return number != 0 && slot < state.TileSetNames.Count
            && state.TileSheetOf(state.TileSetNames[slot]) is { } sheet
            && sheet.Types.ContainsKey(TileId.Cell(number))
                ? sheet.ShapeOf(TileId.Cell(number))
                : new TileShape(TileType.Empty);
    }
}
