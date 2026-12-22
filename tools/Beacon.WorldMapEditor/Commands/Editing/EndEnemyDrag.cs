namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Lets go of the grabbed enemy, which falls to the floor below if <see cref="EditorState.SnapToFloor"/> is on. A click,
/// which moved nothing, leaves it where it is. Does nothing without a drag.
/// </summary>
public sealed class EndEnemyDrag(FindFloorTile findFloorTile)
{
    public void Execute(EditorState state)
    {
        if (state.EnemyDrag is not { } drag)
        {
            return;
        }

        state.EnemyDrag = null;
        var enemy = state.Enemies[drag.Index];
        if (drag.Moved
            && state.SnapToFloor
            && findFloorTile.Execute(state, start: enemy.Tile) is { } floor
            && floor != enemy.Tile)
        {
            state.Enemies[drag.Index] = enemy with { Tile = floor };
            state.Dirty = true;
        }
    }
}
