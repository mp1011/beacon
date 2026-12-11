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
        var horizontal = new Player { Position = { X = pixel }, Subpixel = { X = subpixel } };
        var vertical = new Player { Position = { Y = pixel }, Subpixel = { Y = subpixel } };

        horizontal.AddSubpixels(amountX: amount, amountY: 0);
        vertical.AddSubpixels(amountX: 0, amountY: amount);

        Assert.Equal(
            expected: (expectedPixel, expectedSubpixel),
            actual: (horizontal.Position.X, horizontal.Subpixel.X)
        );
        Assert.Equal(expected: (expectedPixel, expectedSubpixel), actual: (vertical.Position.Y, vertical.Subpixel.Y));
        Assert.Equal(expected: (0, (sbyte)0), actual: (horizontal.Position.Y, horizontal.Subpixel.Y));
        Assert.Equal(expected: (0, (sbyte)0), actual: (vertical.Position.X, vertical.Subpixel.X));
    }
}
