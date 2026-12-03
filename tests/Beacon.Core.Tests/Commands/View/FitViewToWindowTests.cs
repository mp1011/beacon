using Beacon.Core.Commands.View;
using Beacon.Core.Models.View;

namespace Beacon.Core.Tests.Commands.View;

public sealed class FitViewToWindowTests
{
    [Theory]
    [InlineData(1280, 720, 1280, 720, 0, 0)]
    [InlineData(1920, 1080, 1920, 1080, 0, 0)]
    [InlineData(1366, 768, 1365, 768, 0, 0)] // a hair wider than 16:9
    [InlineData(1920, 400, 711, 400, 604, 0)] // fills the height, centred across
    [InlineData(1000, 900, 1000, 562, 0, 169)] // fills the width, centred down
    [InlineData(300, 200, 300, 168, 0, 16)] // a window smaller than the view shrinks it
    public void FillsTheWindowWidthOrHeightKeepingTheAspectRatioAndCentresTheOtherAxis(
        int windowWidth, int windowHeight, int width, int height, int offsetX, int offsetY)
    {
        var placement = new FitViewToWindow().Execute(windowWidth, windowHeight);

        Assert.Equal(new ViewPlacement(width, height, offsetX, offsetY), placement);
    }
}
