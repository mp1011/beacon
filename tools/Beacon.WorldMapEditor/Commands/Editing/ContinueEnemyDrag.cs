namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Moves the grabbed enemy by as many tiles as the cursor has moved since it was grabbed. Nothing moves until the cursor
/// has travelled <see cref="ContinueRegionDrag.ClickDistance"/> screen pixels, as a press that travels less is a click.
/// </summary>
public sealed class ContinueEnemyDrag
{
    public void Execute(EditorState state, WorldView view, Point screen)
    {
        if (state.EnemyDrag is not { } drag)
        {
            return;
        }

        var dx = screen.X - drag.StartScreen.X;
        var dy = screen.Y - drag.StartScreen.Y;
        if (!drag.Moved && dx * dx + dy * dy < ContinueRegionDrag.ClickDistance * ContinueRegionDrag.ClickDistance)
        {
            return;
        }

        state.EnemyDrag = drag with { Moved = true };
        var tile = new TileCoordinate(
            X: drag.Start.X + (int)Math.Floor(view.WorldX(screen.X)) - drag.Press.X,
            Y: drag.Start.Y + (int)Math.Floor(view.WorldY(screen.Y)) - drag.Press.Y
        );
        if (state.Enemies[drag.Index] is var enemy && enemy.Tile != tile)
        {
            state.Enemies[drag.Index] = enemy with { Tile = tile };
            state.Dirty = true;
        }
    }
}
