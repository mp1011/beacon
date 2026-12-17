namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Draws the visible part of the world: below <see cref="ArtScale"/> the overview bitmap scaled, from there up the tile
/// art over the empty color.
/// </summary>
public sealed class DrawWorldView(WorldImages images)
{
    public const int ArtScale = 8;
    public static readonly Color BackgroundColor = Color.FromArgb(alpha: 255, red: 32, green: 32, blue: 36);

    public void Execute(Graphics graphics, Size canvas, WorldTiles world, WorldView view)
    {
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
            DrawArt(graphics, world, view, visible);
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

    private void DrawArt(Graphics graphics, WorldTiles world, WorldView view, Rectangle visible)
    {
        using var empty = new SolidBrush(RenderWorldOverview.EmptyColor);
        graphics.FillRectangle(brush: empty, rect: ScreenRect(view, tiles: visible));

        foreach (var (id, runs) in Runs(world, view, visible))
        {
            // One textured fill per kind of tile is far faster than drawing each tile's image.
            var sheet = images.TileSheet!;
            var columns = sheet.Width / TileMap.TileSize;
            using var brush = new TextureBrush(
                image: sheet,
                dstRect: new Rectangle(
                    x: (id - 1) % columns * TileMap.TileSize,
                    y: (id - 1) / columns * TileMap.TileSize,
                    width: TileMap.TileSize,
                    height: TileMap.TileSize
                )
            );
            var zoom = (float)(view.Scale / TileMap.TileSize);
            brush.TranslateTransform(dx: (float)view.ScreenX(0), dy: (float)view.ScreenY(world.TopY));
            brush.ScaleTransform(sx: zoom, sy: zoom);
            graphics.FillRectangles(brush, rects: runs.ToArray());
        }
    }

    /// <summary>The screen rectangles of the horizontal runs of each tile id in the visible part.</summary>
    private static Dictionary<int, List<Rectangle>> Runs(WorldTiles world, WorldView view, Rectangle visible)
    {
        var runs = new Dictionary<int, List<Rectangle>>();
        for (var y = visible.Top; y < visible.Bottom; y++)
        {
            var x = visible.Left;
            while (x < visible.Right)
            {
                var start = x;
                var id = world.At(x, y);
                while (x < visible.Right && world.At(x, y) == id)
                {
                    x++;
                }

                if (id == WorldTiles.Empty)
                {
                    continue;
                }

                if (!runs.TryGetValue(key: id, value: out var ofId))
                {
                    ofId = [];
                    runs.Add(key: id, value: ofId);
                }

                ofId.Add(ScreenRect(view, tiles: new Rectangle(x: start, y, width: x - start, height: 1)));
            }
        }

        return runs;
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
