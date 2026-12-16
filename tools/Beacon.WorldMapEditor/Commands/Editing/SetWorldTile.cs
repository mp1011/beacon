namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Puts a tile into the world and its overview, keeping <see cref="EditorState.Painted"/> and the unsaved-changes flag.
/// Does nothing off the world or when the tile already holds the id.
/// </summary>
public sealed class SetWorldTile(WorldImages images)
{
    public void Execute(EditorState state, TileCoordinate tile, int id)
    {
        if (state.World is not { } world
            || tile.X < 0 || tile.X >= world.Width || tile.Y < world.TopY || tile.Y >= world.BottomY)
        {
            return;
        }

        var row = tile.Y - world.TopY;
        var current = world.Tiles[tile.X, row];
        if (current == id)
        {
            return;
        }

        if (!state.Painted.TryGetValue(key: tile, value: out var generated))
        {
            state.Painted.Add(key: tile, value: current);
        }
        else if (generated == id)
        {
            state.Painted.Remove(tile);
        }

        world.Tiles[tile.X, row] = id;
        images.Overview?.SetPixel(x: tile.X, y: row, color: RenderWorldOverview.ColorOf(id));
        state.Dirty = true;
    }
}
