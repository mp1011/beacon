namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>The warning for drawn tiles that no region file will hold, or nothing when there are none.</summary>
public sealed class DescribeUnsavedTiles
{
    public string Execute(EditorState state)
    {
        var outside = state.Painted.Keys.Count(
            tile => !state.Regions.Any(region => region.Bounds.Contains(x: tile.X, y: tile.Y))
        );
        return outside switch
        {
            0 => "",
            1 => "1 drawn tile is outside every region and will not be saved.",
            _ => $"{outside} drawn tiles are outside every region and will not be saved.",
        };
    }
}
