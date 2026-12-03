using Beacon.Core.Commands.View;
using Beacon.Core.Models.View;

namespace Beacon.Core.Tests.Commands.View;

public sealed class FitViewToWindowTests
{
    [Theory]
    [InlineData(1280, 720, 4, 0, 0)]
    [InlineData(1366, 768, 4, 43, 24)]
    [InlineData(1920, 1080, 6, 0, 0)]
    [InlineData(1920, 400, 2, 640, 20)] // height is the limiting side
    [InlineData(700, 1000, 2, 30, 320)] // width is the limiting side
    [InlineData(300, 200, 1, -10, 10)] // never below 1: a narrow window crops evenly
    public void UsesTheLargestIntegerScaleThatFitsAndCentres(int width, int height, int scale, int offsetX, int offsetY)
    {
        var placement = new FitViewToWindow().Execute(width, height);

        Assert.Equal(new ViewPlacement(scale, offsetX, offsetY), placement);
    }
}
