namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Grabs and selects the enemy under the left button going down. Where there is none, selects none.</summary>
public sealed class BeginEnemyDrag(FindWorldEnemy findWorldEnemy)
{
    public void Execute(EditorState state, WorldView view, Point screen)
    {
        var index = findWorldEnemy.Execute(state, view, screen);
        state.SelectedEnemy = index;
        state.EnemyDrag = index < 0
            ? null
            : new EnemyDrag(
                index,
                Start: state.Enemies[index].Tile,
                Press: new TileCoordinate(
                    X: (int)Math.Floor(view.WorldX(screen.X)),
                    Y: (int)Math.Floor(view.WorldY(screen.Y))
                ),
                StartScreen: screen
            );
    }
}
