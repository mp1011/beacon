namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Adds an enemy of a type on the tile at the centre of the view, or on the floor below it if
/// <see cref="EditorState.SnapToFloor"/> is on, and selects it.
/// </summary>
public sealed class AddWorldEnemy(FindFloorTile findFloorTile)
{
    public void Execute(EditorState state, WorldView view, Size canvas, string type)
    {
        var center = view.CenterTile(canvas);
        var floor = state.SnapToFloor ? findFloorTile.Execute(state, start: center) : null;
        state.Enemies.Add(new EnemySpawn(type, Tile: floor ?? center));
        state.SelectedEnemy = state.Enemies.Count - 1;
        state.Dirty = true;
    }
}
