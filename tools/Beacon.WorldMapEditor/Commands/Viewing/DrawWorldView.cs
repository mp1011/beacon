namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Draws the visible part of the world: below <see cref="ArtScale"/> the overview bitmap scaled, from there up the tile
/// art over the empty color.
/// </summary>
public sealed class DrawWorldView(WorldImages images, LocateTileArt locateArt)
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
        if (view.Scale < ArtScale)
        {
            DrawOverview(graphics, world, view, visible);
        }
        else
        {
            DrawArt(graphics, state, view, visible);
        }
    }

    private void DrawOverview(Graphics graphics, WorldTiles world, WorldView view, Rectangle visible)
    {
        using var attributes = new ImageAttributes();
        attributes.SetWrapMode(WrapMode.TileFlipXY);
        var screen = ScreenRect(view, tiles: visible);
        graphics.DrawImage(
            image: images.Overview!,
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
        var world = state.World!;
        using var empty = new SolidBrush(RenderWorldOverview.EmptyColor);
        graphics.FillRectangle(brush: empty, rect: ScreenRect(view, tiles: visible));

        // Drawn one by one: a scaled TextureBrush ignores the interpolation mode and blurs the art.
        for (var y = visible.Top; y < visible.Bottom; y++)
        {
            for (var x = visible.Left; x < visible.Right; x++)
            {
                if (locateArt.Execute(state, number: world.At(x, y)) is { } art)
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
