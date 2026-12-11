namespace Beacon.Core.Commands.View;

/// <summary>
/// Scales the virtual view by the largest whole multiple that fits the window, so every world pixel covers the same
/// number of window pixels, and centres it (letterboxing the rest). A window smaller than the view shrinks it to fit
/// instead, keeping its aspect ratio.
/// </summary>
public sealed class FitViewToWindow
{
    public ViewPlacement Execute(int windowWidth, int windowHeight)
    {
        var scale = Math.Min(windowWidth / Camera.ViewWidth, windowHeight / Camera.ViewHeight);
        int width, height;

        if (scale >= 1)
        {
            width = Camera.ViewWidth * scale;
            height = Camera.ViewHeight * scale;
        }
        else
        {
            // Cross-multiplied so the comparison of aspect ratios stays in integers.
            var fillsWidth = windowWidth * Camera.ViewHeight <= windowHeight * Camera.ViewWidth;
            width = fillsWidth ? windowWidth : windowHeight * Camera.ViewWidth / Camera.ViewHeight;
            height = fillsWidth ? windowWidth * Camera.ViewHeight / Camera.ViewWidth : windowHeight;
        }

        return new ViewPlacement(
            width,
            height,
            OffsetX: (windowWidth - width) / 2,
            OffsetY: (windowHeight - height) / 2
        );
    }
}
