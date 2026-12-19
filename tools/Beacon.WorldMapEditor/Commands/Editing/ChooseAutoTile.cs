namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Chooses what drawing the selected tile puts on a tile of the layer being drawn. Each of the four neighbors that shares the
/// selected tile's set and auto group allows the tiles its list facing this tile names (the left neighbor's right list, and so
/// on); a blank list allows anything. One of the tiles allowed by the most neighbors is picked at random, so neighbors that
/// disagree still give a tile. With no group or no list to follow it is the selected tile. If the tile already there is one of
/// the choices it is kept, or, on a reroll, replaced by another unless it is the only one.
/// </summary>
public sealed class ChooseAutoTile(Random random)
{
    public int Execute(EditorState state, TileCoordinate tile, bool reroll)
    {
        var slot = TileId.Slot(state.SelectedTile);
        if (slot >= state.TileSetNames.Count
            || state.TileSheetOf(state.TileSetNames[slot])?.AutoTiles is not { } rules
            || !rules.TryGetValue(key: TileId.Cell(state.SelectedTile), value: out var selected))
        {
            return state.SelectedTile;
        }

        AutoTileRule? Neighbor(int dx, int dy)
        {
            var id = TileAt(state, x: tile.X + dx, y: tile.Y + dy);
            var rule = TileId.Slot(id) == slot ? rules.GetValueOrDefault(TileId.Cell(id)) : null;
            return rule?.Group == selected.Group ? rule : null;
        }

        IReadOnlyList<int>?[] facing =
        [
            Neighbor(dx: -1, dy: 0)?.Right,
            Neighbor(dx: 1, dy: 0)?.Left,
            Neighbor(dx: 0, dy: -1)?.Bottom,
            Neighbor(dx: 0, dy: 1)?.Top,
        ];
        var byVotes = facing
            .SelectMany(allowed => allowed?.Distinct() ?? [])
            .Where(cell => rules.GetValueOrDefault(cell)?.Group == selected.Group)
            .CountBy(cell => cell)
            .ToList();
        if (byVotes.Count == 0)
        {
            return state.SelectedTile;
        }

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
