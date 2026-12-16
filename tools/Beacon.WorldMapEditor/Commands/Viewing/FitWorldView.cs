namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>Shows the whole world, centred and as large as the canvas allows.</summary>
public sealed class FitWorldView
{
    public void Execute(WorldView view, Size canvas, WorldTiles world)
    {
        view.Scale = Scale(canvas, world);
        view.Left = (world.Width - canvas.Width / view.Scale) / 2;
        view.Top = world.TopY + (world.Height - canvas.Height / view.Scale) / 2;
        view.Fitted = true;
    }

    /// <summary>The scale that fits the whole world, never above <see cref="ZoomView.MaxScale"/>.</summary>
    internal static double Scale(Size canvas, WorldTiles world) =>
        Math.Min(
            Math.Min(
                Math.Max(1, canvas.Width) / (double)world.Width,
                Math.Max(1, canvas.Height) / (double)world.Height
            ),
            val2: ZoomView.MaxScale
        );
}
