using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Actors;

namespace Beacon.Core.Tests.Interfaces.Spatial;

public class MovableExtensionsTests
{
    [Theory]
    [InlineData(10, 0, 100, 10, 100)]     // a fraction accumulates without moving the pixel
    [InlineData(10, 100, 27, 10, 127)]    // the largest subpixel
    [InlineData(10, 127, 1, 11, -127)]    // rolls over upward
    [InlineData(10, -127, -1, 9, 127)]    // rolls over downward
    [InlineData(10, 0, -127, 10, -127)]
    [InlineData(10, 0, 383, 12, -127)]    // more than a pixel at once
    [InlineData(10, 0, -383, 8, 127)]
    [InlineData(10, 0, 1530, 16, 0)]
    [InlineData(-3, -100, -100, -4, 55)]  // negative world coordinates
    [InlineData(10, 127, -254, 10, -127)] // reversing within a pixel
    public void CarriesIntoThePixelOnlyWhenTheSubpixelWouldRollOver(
        int pixel, sbyte subpixel, int amount, int expectedPixel, sbyte expectedSubpixel)
    {
        var horizontal = new Player { X = pixel, SubpixelX = subpixel };
        var vertical = new Player { Y = pixel, SubpixelY = subpixel };

        horizontal.AddSubpixels(amount, 0);
        vertical.AddSubpixels(0, amount);

        Assert.Equal((expectedPixel, expectedSubpixel), (horizontal.X, horizontal.SubpixelX));
        Assert.Equal((expectedPixel, expectedSubpixel), (vertical.Y, vertical.SubpixelY));
        Assert.Equal((0, (sbyte)0), (horizontal.Y, horizontal.SubpixelY));
        Assert.Equal((0, (sbyte)0), (vertical.X, vertical.SubpixelX));
    }
}
