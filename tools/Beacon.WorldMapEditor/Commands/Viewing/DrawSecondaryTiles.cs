namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Draws the tiles of the Secondary Regions over the map in Tiles mode, by ascending Order, each at the opacity the
/// <see cref="LayerVisibility"/> gives it: the tile art from <see cref="DrawWorldView.ArtScale"/> up, flat colors below it.
/// Only tiles in view are drawn.
/// </summary>
public sealed class DrawSecondaryTiles(WorldImages images, ResolveLayerOpacity resolveOpacity)
{
    public void Execute(Graphics graphics, Size canvas, EditorState state, WorldView view)
    {
        if (state.Mode != EditorMode.Tiles)
        {
            return;
        }

        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        var left = (int)Math.Floor(view.WorldX(0));
        var right = (int)Math.Ceiling(view.WorldX(canvas.Width));
        var top = (int)Math.Floor(view.WorldY(0));
        var bottom = (int)Math.Ceiling(view.WorldY(canvas.Height));
        foreach (var region in state.SecondaryRegions.OrderBy(region => region.Layer!.Order))
        {
            var opacity = resolveOpacity.Execute(
                state.LayerVisibility,
                activeLayer: state.DrawTarget,
                layer: region.Name
            );
            if (opacity <= 0 || !state.SecondaryTiles.TryGetValue(key: region.Name, value: out var tiles))
            {
                continue;
            }

            using var attributes = new ImageAttributes();
            attributes.SetColorMatrix(
                newColorMatrix: new ColorMatrix { Matrix33 = (float)opacity },
                mode: ColorMatrixFlag.Default,
                type: ColorAdjustType.Bitmap
            );
            foreach (var (tile, id) in tiles)
            {
                if (tile.X < left || tile.X >= right || tile.Y < top || tile.Y >= bottom)
                {
                    continue;
                }

                DrawTile(graphics, view, tile, id, opacity, attributes);
            }
        }
    }

    private void DrawTile(
        Graphics graphics,
        WorldView view,
        TileCoordinate tile,
        int id,
        double opacity,
        ImageAttributes attributes
    )
    {
        var area = Rectangle.FromLTRB(
            left: (int)Math.Round(view.ScreenX(tile.X)),
            top: (int)Math.Round(view.ScreenY(tile.Y)),
            right: (int)Math.Round(view.ScreenX(tile.X + 1)),
            bottom: (int)Math.Round(view.ScreenY(tile.Y + 1))
        );
        var sheet = images.TileSheet;
        if (view.Scale >= DrawWorldView.ArtScale && sheet is not null)
        {
            var columns = sheet.Width / TileMap.TileSize;
            graphics.DrawImage(
                image: sheet,
                destRect: area,
                srcX: (id - 1) % columns * TileMap.TileSize,
                srcY: (id - 1) / columns * TileMap.TileSize,
                srcWidth: TileMap.TileSize,
                srcHeight: TileMap.TileSize,
                srcUnit: GraphicsUnit.Pixel,
                imageAttrs: attributes
            );
        }
        else
        {
            using var brush = new SolidBrush(
                Color.FromArgb(alpha: (int)Math.Round(255 * opacity), baseColor: RenderWorldOverview.ColorOf(id))
            );
            graphics.FillRectangle(brush, rect: area);
        }
    }
}
