namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// The tile an enemy on a tile falls to: the first one at or below it that does not collide solidly and has ground
/// directly beneath. Null when there is none, or when the tile is outside every main region.
/// </summary>
/// <remarks>As in <see cref="BuildEditorSolidWindow"/>, outside the main regions is solid, as it is in the game.</remarks>
public sealed class FindFloorTile(FindWorldTileType findTileType)
{
    public TileCoordinate? Execute(EditorState state, TileCoordinate start)
    {
        var column = state.Regions
            .Select(region => region.Bounds)
            .Where(bounds => start.X >= bounds.Left && start.X < bounds.Right)
            .ToList();
        if (!column.Any(bounds => Covers(bounds, start.Y)))
        {
            return null;
        }

        var bottom = column.Max(bounds => bounds.Bottom);
        var type = TypeAt(state, column, tile: start);
        for (var y = start.Y; y < bottom; y++)
        {
            var below = TypeAt(state, column, tile: start with { Y = y + 1 });
            if (!type.CollidesSolidly && below.IsGround)
            {
                return start with { Y = y };
            }

            type = below;
        }

        return null;
    }

    private TileType TypeAt(EditorState state, List<Rectangle> column, TileCoordinate tile)
    {
        if (!column.Any(bounds => Covers(bounds, tile.Y)))
        {
            return TileType.Solid;
        }

        // A region's tiles outside the generated world are empty, as its file stores them.
        return state.World is { } world
            && tile.X >= 0 && tile.X < world.Width && tile.Y >= world.TopY && tile.Y < world.BottomY
                ? findTileType.Execute(state, number: world.At(tile.X, tile.Y)) ?? TileType.Empty
                : TileType.Empty;
    }

    private static bool Covers(Rectangle bounds, int y) => y >= bounds.Top && y < bounds.Bottom;
}
