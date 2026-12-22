namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// In Beacons, Tiles and View Light Levels modes, draws each Beacon's sprite behind the solid tiles, as the game does; zoomed out too far to
/// see it, a dot marks the Beacon instead. In Beacons mode it also outlines the selected one and circles how far its
/// light can reach: to where the last, unbounded Dark Level begins.
/// </summary>
public sealed class DrawWorldBeacons(DarkLevelBands darkLevelBands, WorldImages images, LocateBeaconArt locateBeaconArt)
{
    private const int MarkerRadius = 5;

    public static readonly Color SelectionColor = Color.White;
    public static readonly Color ReachColor = Color.FromArgb(alpha: 255, red: 255, green: 255, blue: 0);

    public void Execute(Graphics graphics, EditorState state, WorldView view)
    {
        if (state.Mode == EditorMode.Regions || darkLevelBands.Bands is not [.., { UpToDistance: { } reach }, _])
        {
            return;
        }

        using var circle = new Pen(ReachColor, width: 2);
        using var fill = new SolidBrush(ReachColor);
        using var edge = new Pen(Color.Black, width: 1);
        using var selection = new Pen(SelectionColor, width: 2);
        var editing = state.Mode == EditorMode.Beacons;
        var radius = (float)(reach * view.Scale);
        for (var i = 0; i < state.Beacons.Count; i++)
        {
            var beacon = state.Beacons[i];
            var x = (float)view.ScreenX(beacon.X + 0.5);
            var y = (float)view.ScreenY(beacon.Y + 0.5);
            var marker = new RectangleF(
                x: x - MarkerRadius,
                y: y - MarkerRadius,
                width: 2 * MarkerRadius,
                height: 2 * MarkerRadius
            );
            var places = images.BeaconParts.Select(part => locateBeaconArt.Execute(view, beacon, part)).ToList();
            var art = places.Count > 0 ? places.Aggregate(RectangleF.Union) : marker;
            var tooSmall = images.BeaconSheet is null || places.Count == 0 || art.Width < marker.Width;
            if (!tooSmall)
            {
                DrawSprite(graphics, state.World, view, places, area: art);
            }

            // The map is drawn offset by half a pixel, which would blur lines.
            graphics.PixelOffsetMode = PixelOffsetMode.Default;
            if (editing)
            {
                graphics.DrawEllipse(pen: circle, x: x - radius, y: y - radius, width: 2 * radius, height: 2 * radius);
            }

            if (tooSmall)
            {
                graphics.FillEllipse(brush: fill, rect: marker);
                graphics.DrawEllipse(pen: edge, rect: marker);
            }

            if (editing && i == state.SelectedBeacon)
            {
                var around = tooSmall ? marker : art;
                around.Inflate(x: 1, y: 1);
                graphics.DrawRectangle(
                    pen: selection,
                    around.X,
                    around.Y,
                    around.Width,
                    around.Height
                );
            }
        }
    }

    private void DrawSprite(Graphics graphics, WorldTiles? world, WorldView view, List<RectangleF> places, RectangleF area)
    {
        var unclipped = graphics.Save();
        if (world is not null)
        {
            ExcludeSolidTiles(graphics, world, view, area);
        }

        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        for (var i = 0; i < places.Count; i++)
        {
            var region = images.BeaconParts[i].Frame.Region;
            graphics.DrawImage(
                image: images.BeaconSheet!,
                destRect: places[i],
                srcRect: new RectangleF(region.X, region.Y, region.Width, region.Height),
                srcUnit: GraphicsUnit.Pixel
            );
        }

        graphics.Restore(unclipped);
    }

    /// <summary>
    /// Clips the solid tiles (all but the empty ones, water included) out of what is drawn over the area, which leaves the
    /// map's own drawing of them in front. Edges are rounded as <see cref="DrawWorldView"/> rounds them.
    /// </summary>
    private static void ExcludeSolidTiles(Graphics graphics, WorldTiles world, WorldView view, RectangleF area)
    {
        var left = Math.Max(0, (int)Math.Floor(view.WorldX(area.Left)));
        var top = Math.Max(world.TopY, (int)Math.Floor(view.WorldY(area.Top)));
        var right = Math.Min(world.Width, (int)Math.Ceiling(view.WorldX(area.Right)));
        var bottom = Math.Min(world.BottomY, (int)Math.Ceiling(view.WorldY(area.Bottom)));

        // The clip is in whole pixels, whatever offset the last drawing left.
        graphics.PixelOffsetMode = PixelOffsetMode.Default;
        for (var y = top; y < bottom; y++)
        {
            for (var x = left; x < right; x++)
            {
                if (world.At(x, y) != WorldTiles.Empty)
                {
                    graphics.ExcludeClip(Rectangle.FromLTRB(
                        left: (int)Math.Round(view.ScreenX(x)),
                        top: (int)Math.Round(view.ScreenY(y)),
                        right: (int)Math.Round(view.ScreenX(x + 1)),
                        bottom: (int)Math.Round(view.ScreenY(y + 1))
                    ));
                }
            }
        }
    }
}
