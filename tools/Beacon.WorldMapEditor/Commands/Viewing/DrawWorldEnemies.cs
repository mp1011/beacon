namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// In Object Placement mode, draws each enemy's art on its tile; zoomed out too far to see it, or with no art, a dot marks
/// the enemy instead. The selected one is outlined, in front of them all.
/// </summary>
public sealed class DrawWorldEnemies(WorldImages images, LocateEnemyArt locateEnemyArt)
{
    private const int MarkerRadius = 5;

    public static readonly Color MarkerColor = Color.FromArgb(alpha: 255, red: 255, green: 60, blue: 160);
    public static readonly Color SelectionColor = Color.White;

    public void Execute(Graphics graphics, EditorState state, WorldView view)
    {
        if (state.Mode != EditorMode.ObjectPlacement)
        {
            return;
        }

        using var fill = new SolidBrush(MarkerColor);
        using var edge = new Pen(Color.Black, width: 1);
        RectangleF? selected = null;
        for (var i = 0; i < state.Enemies.Count; i++)
        {
            var (type, tile) = state.Enemies[i];
            if (images.EnemyArt.TryGetValue(key: type, value: out var art))
            {
                var destination = locateEnemyArt.Execute(view, tile, art.Frame);
                if (destination.Width >= 2 * MarkerRadius)
                {
                    DrawArt(graphics, art, destination);
                    selected = i == state.SelectedEnemy ? destination : selected;
                    continue;
                }
            }

            // The map is drawn offset by half a pixel, which would blur lines.
            graphics.PixelOffsetMode = PixelOffsetMode.Default;
            var marker = new RectangleF(
                x: (float)view.ScreenX(tile.X + 0.5) - MarkerRadius,
                y: (float)view.ScreenY(tile.Y + 0.5) - MarkerRadius,
                width: 2 * MarkerRadius,
                height: 2 * MarkerRadius
            );
            graphics.FillEllipse(brush: fill, rect: marker);
            graphics.DrawEllipse(pen: edge, rect: marker);
            selected = i == state.SelectedEnemy ? marker : selected;
        }

        if (selected is { } around)
        {
            using var selection = new Pen(SelectionColor, width: 2);
            around.Inflate(x: 1, y: 1);
            graphics.PixelOffsetMode = PixelOffsetMode.Default;
            graphics.DrawRectangle(
                pen: selection,
                around.X,
                around.Y,
                around.Width,
                around.Height
            );
        }
    }

    private static void DrawArt(Graphics graphics, EnemyArt art, RectangleF destination)
    {
        var region = art.Frame.Region;
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        graphics.DrawImage(
            image: art.Sheet,
            destRect: destination,
            srcRect: new RectangleF(region.X, region.Y, region.Width, region.Height),
            srcUnit: GraphicsUnit.Pixel
        );
    }
}
