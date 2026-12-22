namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Draws the visible part of the world: below <see cref="ArtScale"/> the overview bitmap scaled, from there up the tile
/// art over the empty color. In View Light Levels mode it draws <see cref="WorldImages.LightLevels"/> instead of the
/// overview and the empty color, and from <see cref="ArtScale"/> up only the art of solid and window tiles over it.
/// </summary>
public sealed class DrawWorldView(WorldImages images, LocateTileArt locateArt, FindWorldTileType findTileType)
{
    public const int ArtScale = 8;
    public static readonly Color BackgroundColor = Color.FromArgb(alpha: 255, red: 32, green: 32, blue: 36);

    public void Execute(Graphics graphics, Size canvas, EditorState state, WorldView view)
    {
        var world = state.World!;
        graphics.Clear(BackgroundColor);
        var left = Math.Max(0, (int)Math.Floor(view.WorldX(0)));
        var top = Math.Max(world.TopY, (int)Math.Floor(view.WorldY(0)));
        var right = Math.Min(world.Width, (int)Math.Ceiling(view.WorldX(canvas.Width)));
        var bottom = Math.Min(world.BottomY, (int)Math.Ceiling(view.WorldY(canvas.Height)));
        if (left >= right || top >= bottom)
        {
            return;
        }

        var visible = Rectangle.FromLTRB(left, top, right, bottom);
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        if (state.Mode == EditorMode.ViewLightLevels)
        {
            if (images.LightLevels is { } light)
            {
                DrawOverview(graphics, picture: light, world, view, visible);
                if (view.Scale >= ArtScale)
                {
                    DrawTileArt(graphics, state, view, visible, onlyLightBlockers: true);
                }
            }
        }
        else if (view.Scale < ArtScale)
        {
            DrawOverview(graphics, picture: images.Overview!, world, view, visible);
        }
        else
        {
            DrawArt(graphics, state, view, visible);
        }
    }

    /// <summary>Draws the visible part of a one-pixel-per-tile picture of the whole world, scaled.</summary>
    private static void DrawOverview(Graphics graphics, Image picture, WorldTiles world, WorldView view, Rectangle visible)
    {
        using var attributes = new ImageAttributes();
        attributes.SetWrapMode(WrapMode.TileFlipXY);
        var screen = ScreenRect(view, tiles: visible);
        graphics.DrawImage(
            image: picture,
            destPoints:
            [
                new Point(x: screen.Left, y: screen.Top),
                new Point(x: screen.Right, y: screen.Top),
                new Point(x: screen.Left, y: screen.Bottom),
            ],
            srcRect: new Rectangle(visible.X, y: visible.Y - world.TopY, visible.Width, visible.Height),
            srcUnit: GraphicsUnit.Pixel,
            imageAttr: attributes
        );
    }

    private void DrawArt(Graphics graphics, EditorState state, WorldView view, Rectangle visible)
    {
        using var empty = new SolidBrush(RenderWorldOverview.EmptyColor);
        graphics.FillRectangle(brush: empty, rect: ScreenRect(view, tiles: visible));
        DrawTileArt(graphics, state, view, visible, onlyLightBlockers: false);
    }

    /// <summary>Draws each visible tile's art, or with <paramref name="onlyLightBlockers"/> only solid and window tiles'.</summary>
    private void DrawTileArt(Graphics graphics, EditorState state, WorldView view, Rectangle visible, bool onlyLightBlockers)
    {
        var world = state.World!;

        // Drawn one by one: a scaled TextureBrush ignores the interpolation mode and blurs the art.
        for (var y = visible.Top; y < visible.Bottom; y++)
        {
            for (var x = visible.Left; x < visible.Right; x++)
            {
                var number = world.At(x, y);
                if (onlyLightBlockers && findTileType.Execute(state, number) is not (TileType.Solid or TileType.Window))
                {
                    continue;
                }

                if (locateArt.Execute(state, number) is { } art)
                {
                    graphics.DrawImage(
                        image: art.Image,
                        destRect: ScreenRect(view, tiles: new Rectangle(x, y, width: 1, height: 1)),
                        srcRect: art.Source,
                        srcUnit: GraphicsUnit.Pixel
                    );
                }
            }
        }
    }

    /// <summary>Edges are rounded on their own, so that neighbouring rectangles meet without seams.</summary>
    private static Rectangle ScreenRect(WorldView view, Rectangle tiles) =>
        Rectangle.FromLTRB(
            left: (int)Math.Round(view.ScreenX(tiles.Left)),
            top: (int)Math.Round(view.ScreenY(tiles.Top)),
            right: (int)Math.Round(view.ScreenX(tiles.Right)),
            bottom: (int)Math.Round(view.ScreenY(tiles.Bottom))
        );
}
