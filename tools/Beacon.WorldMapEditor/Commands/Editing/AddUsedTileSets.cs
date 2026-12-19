namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Keeps the rule that a region lists every tile set its tiles use: appends to each region's list, in catalog order, the sets
/// of the tiles inside its bounds (a main region's are the world's non-empty tiles there, a Secondary Region's the ones drawn
/// in it) that it does not list yet. Marks the document unsaved only if a list changed. Call after an edit other than painting
/// that can bring in tiles of an unlisted set, and when a stroke ends.
/// </summary>
public sealed class AddUsedTileSets
{
    public void Execute(EditorState state)
    {
        Fix(state, state.Regions);
        Fix(state, state.SecondaryRegions);
    }

    private static void Fix(EditorState state, List<WorldRegion> regions)
    {
        for (var i = 0; i < regions.Count; i++)
        {
            var region = regions[i];
            var missing = SlotsUsed(state, region)
                .OrderBy(slot => slot)
                .Where(slot => slot < state.TileSetNames.Count && !region.Sets.Contains(state.TileSetNames[slot]))
                .Select(slot => state.TileSetNames[slot])
                .ToList();
            if (missing.Count > 0)
            {
                regions[i] = region with { TileSets = [.. region.Sets, .. missing] };
                state.Dirty = true;
            }
        }
    }

    private static HashSet<int> SlotsUsed(EditorState state, WorldRegion region)
    {
        var slots = new HashSet<int>();
        if (region.Layer is not null)
        {
            if (state.SecondaryTiles.TryGetValue(key: region.Name, value: out var own))
            {
                foreach (var (tile, number) in own)
                {
                    if (number != 0 && region.Bounds.Contains(x: tile.X, y: tile.Y))
                    {
                        slots.Add(TileId.Slot(number));
                    }
                }
            }

            return slots;
        }

        if (state.World is not { } world)
        {
            return slots;
        }

        for (var y = Math.Max(region.Bounds.Top, world.TopY); y < Math.Min(region.Bounds.Bottom, world.BottomY); y++)
        {
            for (var x = Math.Max(region.Bounds.Left, 0); x < Math.Min(region.Bounds.Right, world.Width); x++)
            {
                if (world.At(x, y) != WorldTiles.Empty)
                {
                    slots.Add(TileId.Slot(world.At(x, y)));
                }
            }
        }

        return slots;
    }
}
