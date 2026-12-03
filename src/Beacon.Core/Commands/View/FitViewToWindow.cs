using Beacon.Core.Models.View;

namespace Beacon.Core.Commands.View;

/// <summary>Finds the largest integer scale of the virtual view that fits the window, centred.</summary>
public sealed class FitViewToWindow
{
    public ViewPlacement Execute(int windowWidth, int windowHeight)
    {
        var scale = Math.Max(1, Math.Min(windowWidth / Camera.ViewWidth, windowHeight / Camera.ViewHeight));
        return new ViewPlacement(
            scale,
            (windowWidth - Camera.ViewWidth * scale) / 2,
            (windowHeight - Camera.ViewHeight * scale) / 2);
    }
}
