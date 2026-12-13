namespace Beacon.Core.Commands.View;

/// <summary>
/// Scales the virtual screen by the largest whole multiple that fits the window, so every world pixel covers the same
/// number of window pixels, and centres it (letterboxing the rest). A window smaller than the view shrinks it to fit
/// instead, keeping its aspect ratio.
/// </summary>
public sealed class FitViewToWindow
{
    public ViewPlacement Execute(int windowWidth, int windowHeight)
    {
        var scale = Math.Min(windowWidth / ScreenLayout.Width, windowHeight / ScreenLayout.Height);
        int width, height;

        if (scale >= 1)
        {
            width = ScreenLayout.Width * scale;
            height = ScreenLayout.Height * scale;
        }
        else
        {
            // Cross-multiplied so the comparison of aspect ratios stays in integers.
            var fillsWidth = windowWidth * ScreenLayout.Height <= windowHeight * ScreenLayout.Width;
            width = fillsWidth ? windowWidth : windowHeight * ScreenLayout.Width / ScreenLayout.Height;
            height = fillsWidth ? windowWidth * ScreenLayout.Height / ScreenLayout.Width : windowHeight;
        }

        return new ViewPlacement(
            width,
            height,
            OffsetX: (windowWidth - width) / 2,
            OffsetY: (windowHeight - height) / 2
        );
    }
}
