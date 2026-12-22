namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Removes the selected enemy. Does nothing during a drag, which holds on to it.</summary>
public sealed class DeleteWorldEnemy
{
    public void Execute(EditorState state)
    {
        var index = state.SelectedEnemy;
        if (state.EnemyDrag is not null || index < 0 || index >= state.Enemies.Count)
        {
            return;
        }

        state.Enemies.RemoveAt(index);
        state.SelectedEnemy = -1;
        state.Dirty = true;
    }
}
