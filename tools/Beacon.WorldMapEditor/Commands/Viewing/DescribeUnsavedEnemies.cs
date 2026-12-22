namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>The warning for enemies that no region file will hold, or nothing when there are none.</summary>
public sealed class DescribeUnsavedEnemies
{
    public string Execute(EditorState state)
    {
        var outside = state.Enemies.Count(
            enemy => !state.Regions.Any(region => region.Bounds.Contains(x: enemy.Tile.X, y: enemy.Tile.Y))
        );
        return outside switch
        {
            0 => "",
            1 => "1 enemy is outside every region and will not be saved.",
            _ => $"{outside} enemies are outside every region and will not be saved.",
        };
    }
}
