namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// The index of the enemy under a screen point, or -1. The one whose tile is nearest wins, and the one drawn on top of
/// equally near ones. An enemy is grabbed anywhere on its sprite or tile, and within <see cref="GrabDistance"/> pixels when
/// the tile is smaller. Nearness is to the tile's centre.
/// </summary>
public sealed class FindWorldEnemy(WorldImages images, LocateEnemyArt locateEnemyArt)
{
    public const int GrabDistance = 8;

    public int Execute(EditorState state, WorldView view, Point screen)
    {
        var reach = Math.Max(GrabDistance, view.Scale / 2);
        var found = -1;
        var nearest = double.PositiveInfinity;
        for (var i = 0; i < state.Enemies.Count; i++)
        {
            var (type, tile) = state.Enemies[i];
            var x = Math.Abs(view.ScreenX(tile.X + 0.5) - screen.X);
            var y = Math.Abs(view.ScreenY(tile.Y + 0.5) - screen.Y);
            var distance = x * x + y * y;
            var onSprite = images.EnemyArt.TryGetValue(key: type, value: out var art)
                && locateEnemyArt.Execute(view, tile, art.Frame).Contains(screen);
            if ((onSprite || (x <= reach && y <= reach)) && distance <= nearest)
            {
                found = i;
                nearest = distance;
            }
        }

        return found;
    }
}
