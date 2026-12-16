namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// In Beacons mode, marks each Beacon and circles how far its light can reach: to where the last, unbounded Dark Level
/// begins.
/// </summary>
public sealed class DrawWorldBeacons(DarkLevelBands darkLevelBands)
{
    private const int MarkerRadius = 5;

    public static readonly Color ReachColor = Color.FromArgb(alpha: 255, red: 255, green: 255, blue: 0);

    public void Execute(Graphics graphics, EditorState state, WorldView view)
    {
        if (state.Mode != EditorMode.Beacons || darkLevelBands.Bands is not [.., { UpToDistance: { } reach }, _])
        {
            return;
        }

        // The map is drawn offset by half a pixel, which would blur lines.
        graphics.PixelOffsetMode = PixelOffsetMode.Default;
        using var circle = new Pen(ReachColor, width: 2);
        using var fill = new SolidBrush(ReachColor);
        using var edge = new Pen(Color.Black, width: 1);
        var radius = (float)(reach * view.Scale);
        foreach (var beacon in state.Beacons)
        {
            var x = (float)view.ScreenX(beacon.X + 0.5);
            var y = (float)view.ScreenY(beacon.Y + 0.5);
            graphics.DrawEllipse(pen: circle, x: x - radius, y: y - radius, width: 2 * radius, height: 2 * radius);

            var marker = new RectangleF(
                x: x - MarkerRadius,
                y: y - MarkerRadius,
                width: 2 * MarkerRadius,
                height: 2 * MarkerRadius
            );
            graphics.FillEllipse(brush: fill, rect: marker);
            graphics.DrawEllipse(pen: edge, rect: marker);
        }
    }
}
