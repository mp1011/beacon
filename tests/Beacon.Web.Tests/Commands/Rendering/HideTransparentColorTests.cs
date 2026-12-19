namespace Beacon.Web.Tests.Commands.Rendering;

public class HideTransparentColorTests
{
    private static Color Opaque(byte r, byte g, byte b) => new(r, g, b, a: (byte)255);

    private static Color Hide(byte r, byte g, byte b) => new HideTransparentColor().Execute(Opaque(r, g, b));

    [Fact]
    public void TheTransparentColorBecomesClear()
    {
        var (red, green, blue) = TileSheet.TransparentColor;

        Assert.Equal(expected: 0, actual: Hide(r: red, g: green, b: blue).A);
    }

    [Theory]
    [InlineData(254, 0, 255)]
    [InlineData(255, 1, 255)]
    [InlineData(255, 0, 254)]
    public void AnyOtherColorIsKept(byte r, byte g, byte b) =>
        Assert.Equal(expected: Opaque(r, g, b), actual: Hide(r, g, b));
}
