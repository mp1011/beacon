using Beacon.Core.Models.View;

namespace Beacon.Core.Commands.View;

/// <summary>
/// Scales the virtual view to fill the window's width or height, whichever it reaches first, keeping its aspect
/// ratio and centring it on the other axis.
/// </summary>
public sealed class FitViewToWindow
{
    public ViewPlacement Execute(int windowWidth, int windowHeight)
    {
        // Cross-multiplied so the comparison of aspect ratios stays in integers.
        var fillsWidth = windowWidth * Camera.ViewHeight <= windowHeight * Camera.ViewWidth;
        var width = fillsWidth ? windowWidth : windowHeight * Camera.ViewWidth / Camera.ViewHeight;
        var height = fillsWidth ? windowWidth * Camera.ViewHeight / Camera.ViewWidth : windowHeight;

        return new ViewPlacement(width, height, (windowWidth - width) / 2, (windowHeight - height) / 2);
    }
}
