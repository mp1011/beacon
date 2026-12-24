namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Chooses what drawing the selected tile puts on a tile of the layer being drawn. Each of the four neighbors that shares the
/// selected tile's set and auto region asks for the tile that continues the region's pattern from it, wrapping around at the
/// region's edges. Along a side one tile long there is no pattern, so those neighbors ask for nothing. The tile asked for by the
/// most neighbors is drawn, one of them at random on a tie. With no region or no neighbor to continue it is the selected tile. If
/// the tile already there is one of the choices it is kept, or, on a reroll, replaced by another unless it is the only one.
/// </summary>
public sealed class ChooseAutoTile(Random random)
{
    public int Execute(EditorState state, TileCoordinate tile, bool reroll)
    {
        var slot = TileId.Slot(state.SelectedTile);
        if (slot >= state.TileSetNames.Count
            || state.TileSheetOf(state.TileSetNames[slot]) is not { } sheet
            || !sheet.AutoTiles.TryGetValue(key: TileId.Cell(state.SelectedTile), value: out var region))
        {
            return state.SelectedTile;
        }

        int[] ContinuedFrom(int dx, int dy)
        {
            var id = TileAt(state, x: tile.X + dx, y: tile.Y + dy);
            var side = dx == 0 ? region.TilesY : region.TilesX;
            if (side == 1 || TileId.Slot(id) != slot || sheet.AutoTiles.GetValueOrDefault(TileId.Cell(id)) != region)
            {
                return [];
            }

            var index = TileId.Cell(id) - 1;
            var x = (index % sheet.Columns - region.Column - dx + region.TilesX) % region.TilesX;
            var y = (index / sheet.Columns - region.Row - dy + region.TilesY) % region.TilesY;
            return [(region.Row + y) * sheet.Columns + region.Column + x + 1];
        }

        int[] continued =
        [
            .. ContinuedFrom(dx: -1, dy: 0),
            .. ContinuedFrom(dx: 1, dy: 0),
            .. ContinuedFrom(dx: 0, dy: -1),
            .. ContinuedFrom(dx: 0, dy: 1),
        ];
        if (continued.Length == 0)
        {
            return state.SelectedTile;
        }

        var byVotes = continued.CountBy(cell => cell).ToList();
        var most = byVotes.Max(entry => entry.Value);
        var choices = byVotes
            .Where(entry => entry.Value == most)
            .Select(entry => TileId.Pack(slot, cell: entry.Key))
            .ToList();

        var current = TileAt(state, tile.X, tile.Y);
        if (choices.Contains(current))
        {
            if (!reroll || choices.Count == 1)
            {
                return current;
            }

            choices.Remove(current);
        }

        return choices[random.Next(choices.Count)];
    }

    /// <summary>The tile number held by the layer being drawn, 0 where it has none.</summary>
    private static int TileAt(EditorState state, int x, int y)
    {
        if (state.DrawTarget is { } region)
        {
            return state.SecondaryTiles.GetValueOrDefault(region)?.GetValueOrDefault(new TileCoordinate(x, y)) ?? 0;
        }

        return state.World is { } world && x >= 0 && x < world.Width && y >= world.TopY && y < world.BottomY
            ? world.At(x, y)
            : WorldTiles.Empty;
    }
}
