namespace Beacon.PixelSnap.Tests.Commands.Matching;

public class FindFirstSpriteTests
{
    private readonly FindFirstSprite _sut = new();
    private readonly RgbaImage _sheet = new(width: 60, height: 60);

    private PixelRegion All => new(X: 0, Y: 0, _sheet.Width, _sheet.Height);

    private void Fill(PixelRegion region)
    {
        for (var y = region.Y; y < region.Y + region.Height; y++)
        {
            for (var x = region.X; x < region.X + region.Width; x++)
            {
                _sheet[x, y] = SyntheticArt.Palette[0];
            }
        }
    }

    [Fact]
    public void Gives_the_bounds_of_the_sprite_nearest_the_top_left()
    {
        var first = new PixelRegion(X: 3, Y: 4, Width: 10, Height: 20);
        Fill(new PixelRegion(X: 23, Y: 2, Width: 10, Height: 22));
        Fill(new PixelRegion(X: 3, Y: 34, Width: 10, Height: 20));
        Fill(first);

        Assert.Equal(expected: first, actual: _sut.Execute(image: _sheet, within: All, alphaThreshold: 128));
    }

    [Fact]
    public void Looks_only_within_the_region()
    {
        var second = new PixelRegion(X: 23, Y: 12, Width: 10, Height: 12);
        Fill(new PixelRegion(X: 3, Y: 4, Width: 10, Height: 20));
        Fill(second);

        var cell = new PixelRegion(X: 20, Y: 0, Width: 20, Height: 30);

        Assert.Equal(expected: second, actual: _sut.Execute(image: _sheet, within: cell, alphaThreshold: 128));
    }

    [Fact]
    public void Skips_specks()
    {
        var sprite = new PixelRegion(X: 10, Y: 8, Width: 12, Height: 20);
        Fill(new PixelRegion(X: 0, Y: 0, Width: 2, Height: 2));
        Fill(sprite);

        Assert.Equal(expected: sprite, actual: _sut.Execute(image: _sheet, within: All, alphaThreshold: 128));
    }

    [Fact]
    public void An_empty_region_has_none()
    {
        Assert.Null(_sut.Execute(image: _sheet, within: All, alphaThreshold: 128));
    }
}
