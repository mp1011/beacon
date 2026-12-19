namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Finishes the drag in progress, listing any tile set the moved or resized region now covers, returning the bounds of a new region drawn where one is allowed.</summary>
public sealed class EndRegionDrag(AddUsedTileSets addUsedTileSets)
{
    public Rectangle? Execute(EditorState state)
    {
        var drawn = state.Drag?.Handle == RegionDragHandle.NewRegion && state.Ghost is { Valid: true } ghost
            ? ghost.Bounds
            : (Rectangle?)null;
        if (state.Drag is not null)
        {
            DropTilesOutsideRegions(state);
            addUsedTileSets.Execute(state);
        }

        state.Drag = null;
        state.Ghost = null;
        return drawn;
    }

    /// <summary>A moved or resized Secondary Region keeps the tiles that still fit inside it.</summary>
    private static void DropTilesOutsideRegions(EditorState state)
    {
        foreach (var region in state.SecondaryRegions)
        {
            if (state.SecondaryTiles.TryGetValue(key: region.Name, value: out var tiles))
            {
                foreach (var tile in tiles.Keys.Where(tile => !Contains(region.Bounds, tile)).ToList())
                {
                    tiles.Remove(tile);
                }
            }
        }
    }

    private static bool Contains(Rectangle bounds, TileCoordinate tile) => bounds.Contains(x: tile.X, y: tile.Y);
}
