namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Draws the selected tile, or erases to water from sea level down and to empty above it, on every tile from the previous one to
/// the one under a screen point. In Secondary Regions mode while a mask is being edited, it masks the tiles (erasing unmasks them) and draws nothing. With a Secondary Region as the draw target the tiles go into it alone and erasing leaves empty. Returns the tile reached, to be passed as the previous one of the next call.
/// </summary>
public sealed class PaintTiles(SetWorldTile setTile, SetSecondaryTile setSecondaryTile, SetSecondaryMask setSecondaryMask)
{
    public TileCoordinate Execute(EditorState state, WorldView view, Point screen, TileCoordinate? previous, bool erase)
    {
        var reached = new TileCoordinate(
            X: (int)Math.Floor(view.WorldX(screen.X)),
            Y: (int)Math.Floor(view.WorldY(screen.Y))
        );
        var from = previous ?? reached;
        var steps = Math.Max(Math.Abs(reached.X - from.X), Math.Abs(reached.Y - from.Y));
        for (var step = 0; step <= steps; step++)
        {
            var along = steps == 0 ? 0 : step / (double)steps;
            var tile = new TileCoordinate(
                X: from.X + (int)Math.Round((reached.X - from.X) * along),
                Y: from.Y + (int)Math.Round((reached.Y - from.Y) * along)
            );
            if (state.MaskRegion is { } masked)
            {
                setSecondaryMask.Execute(state, region: masked.Name, tile, masked: !erase);
                continue;
            }

            if (state.DrawTarget is { } target)
            {
                setSecondaryTile.Execute(state, region: target, tile, id: erase ? 0 : state.SelectedTile);
                continue;
            }

            var erased = tile.Y >= 0 ? WorldTiles.Water : WorldTiles.Empty;
            setTile.Execute(state, tile, id: erase ? erased : state.SelectedTile);
        }

        return reached;
    }
}
