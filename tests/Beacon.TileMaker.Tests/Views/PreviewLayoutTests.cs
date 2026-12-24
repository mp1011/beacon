namespace Beacon.TileMaker.Tests.Views;

public class PreviewLayoutTests
{
    private static readonly Size Image = new(width: 16, height: 16);

    [Fact]
    public void EnlargesByAWholeScaleAndCentres()
    {
        var layout = PreviewLayout.Fit(client: new Size(width: 100, height: 60), Image, repeats: 1)!;
        Assert.Equal(expected: new Rectangle(x: 26, y: 6, width: 48, height: 48), actual: layout.First);
    }

    [Fact]
    public void RepeatsShareTheRoom()
    {
        var layout = PreviewLayout.Fit(client: new Size(width: 100, height: 100), Image, repeats: 3)!;
        Assert.Equal(expected: new Rectangle(x: 2, y: 2, width: 32, height: 32), actual: layout.First);
    }

    [Fact]
    public void ThereIsNoLayoutWithoutRoom() =>
        Assert.Null(PreviewLayout.Fit(client: new Size(width: 0, height: 50), Image, repeats: 1));

    [Theory]
    [InlineData(26, 6, 0, 0)]
    [InlineData(28, 8, 0, 0)]
    [InlineData(29, 9, 1, 1)]
    [InlineData(73, 53, 15, 15)]
    [InlineData(74, 54, 16, 16)]
    [InlineData(25, 5, -1, -1)]
    public void MapsAPositionToThePixelDrawnThere(int x, int y, int pixelX, int pixelY)
    {
        var layout = PreviewLayout.Fit(client: new Size(width: 100, height: 60), Image, repeats: 1)!;
        Assert.Equal(expected: new Point(x: pixelX, y: pixelY), actual: layout.PixelAt(new Point(x, y)));
    }

    [Fact]
    public void MapsPositionsOnAShrunkImage()
    {
        var client = new Size(width: 50, height: 50);
        var layout = PreviewLayout.Fit(client, image: new Size(width: 100, height: 100), repeats: 1)!;
        Assert.Equal(expected: new Point(x: 98, y: 20), actual: layout.PixelAt(new Point(x: 49, y: 10)));
    }
}
