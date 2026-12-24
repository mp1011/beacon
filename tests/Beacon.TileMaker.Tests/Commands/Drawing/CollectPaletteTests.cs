namespace Beacon.TileMaker.Tests.Commands.Drawing;

public class CollectPaletteTests
{
    [Fact]
    public void ListsEachColorOnceDarkToLightAfterTransparency()
    {
        using var image = Pictures.Blank(width: 3, height: 2);
        image.SetPixel(x: 0, y: 0, Color.White);
        image.SetPixel(x: 1, y: 0, Color.Black);
        image.SetPixel(x: 2, y: 1, Color.White);
        image.SetPixel(x: 0, y: 1, Color.Red);

        var palette = new CollectPalette().Execute(image);

        Assert.Equal(
            expected: Pictures.Argb([TileCanvas.Transparent, Color.Black, Color.Red, Color.White]),
            actual: Pictures.Argb(palette)
        );
    }

    [Fact]
    public void OffersTransparencyToAnOpaqueImage()
    {
        using var image = Pictures.Blank(width: 1, height: 1);
        image.SetPixel(x: 0, y: 0, Color.Blue);

        var palette = new CollectPalette().Execute(image);

        Assert.Equal(expected: Pictures.Argb([TileCanvas.Transparent, Color.Blue]), actual: Pictures.Argb(palette));
    }

    [Fact]
    public void EveryFullyTransparentValueIsTheSameColor()
    {
        using var image = Pictures.Blank(width: 2, height: 1);
        image.SetPixel(x: 0, y: 0, Color.FromArgb(alpha: 0, baseColor: Color.White));

        Assert.Single(new CollectPalette().Execute(image));
    }
}
