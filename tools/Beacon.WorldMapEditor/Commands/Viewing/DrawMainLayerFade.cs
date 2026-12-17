namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Fades or hides the Main Layer, once drawn, by covering it with the background color; Tiles mode only. Secondary tiles
/// are drawn after it.
/// </summary>
public sealed class DrawMainLayerFade(ResolveLayerOpacity resolveOpacity)
{
    public void Execute(Graphics graphics, Size canvas, EditorState state)
    {
        if (state.Mode != EditorMode.Tiles)
        {
            return;
        }

        var opacity = resolveOpacity.Execute(state.LayerVisibility, activeLayer: state.DrawTarget, layer: null);
        if (opacity >= 1)
        {
            return;
        }

        var color = Color.FromArgb(
            alpha: (int)Math.Round(255 * (1 - opacity)),
            baseColor: DrawWorldView.BackgroundColor
        );
        using var brush = new SolidBrush(color);
        graphics.FillRectangle(brush, x: 0, y: 0, width: canvas.Width, height: canvas.Height);
    }
}
