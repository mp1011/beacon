using Beacon.Core.Models.View;

namespace Beacon.Core.Tests.Models.View;

public sealed class CameraTests
{
    [Theory]
    [InlineData(0f, 0)]
    [InlineData(10.49f, 10)]
    [InlineData(10.5f, 11)]
    [InlineData(11.5f, 12)] // halves always round up, so scrolling steps evenly
    [InlineData(-10.5f, -10)]
    [InlineData(-10.51f, -11)]
    public void PixelPositionIsTheNearestWholePixel(float position, int pixel)
    {
        var camera = new Camera { X = position, Y = position };

        Assert.Equal((pixel, pixel), (camera.PixelX, camera.PixelY));
    }

    [Theory]
    [InlineData(10f)]
    [InlineData(10.25f)]
    [InlineData(10.5f)]
    [InlineData(10.75f)]
    public void SomethingOnAWholePixelStaysAlignedWithTheTiles(float position)
    {
        var camera = new Camera { X = position, Y = position };

        // Tiles are drawn at their world position minus PixelX/PixelY.
        Assert.Equal((96 - camera.PixelX, 64 - camera.PixelY), (camera.ScreenX(96f), camera.ScreenY(64f)));
    }
}
