namespace Beacon.Core.Tests.Commands.View;

public sealed class FitViewToWindowTests
{
    [Theory]
    [InlineData(1280, 720, 1280, 720, 0, 0)]
    [InlineData(1920, 1080, 1920, 1080, 0, 0)]
    [InlineData(1366, 768, 1280, 720, 43, 24)] // 4x, letterboxed
    [InlineData(1920, 400, 640, 360, 640, 20)] // limited by height to 2x
    [InlineData(1000, 900, 960, 540, 20, 180)] // limited by width to 3x
    [InlineData(300, 200, 300, 168, 0, 16)] // a window smaller than the view shrinks it
    public void ScalesByTheLargestWholeMultipleAndCentresIt(
        int windowWidth, int windowHeight, int width, int height, int offsetX, int offsetY)
    {
        var placement = new FitViewToWindow().Execute(windowWidth, windowHeight);

        Assert.Equal(expected: new ViewPlacement(width, height, offsetX, offsetY), actual: placement);
    }
}
