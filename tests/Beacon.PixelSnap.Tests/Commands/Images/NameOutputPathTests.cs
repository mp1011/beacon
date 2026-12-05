namespace Beacon.PixelSnap.Tests.Commands.Images;

public class NameOutputPathTests
{
    private readonly NameOutputPath _sut = new();

    [Fact]
    public void Replaces_the_extension_with_the_suffix_in_the_same_directory()
    {
        var path = _sut.Execute(Path.Combine("src", "Content", "hero.png"), NameOutputPath.PixelsSuffix);

        Assert.Equal(Path.Combine("src", "Content", "hero.pixels.png"), path);
    }

    [Fact]
    public void Names_the_grid_overlay()
    {
        Assert.Equal("hero.grid.png", _sut.Execute("hero.png", NameOutputPath.GridSuffix));
    }

    [Fact]
    public void Keeps_dots_inside_the_name()
    {
        Assert.Equal("hero.v2.pixels.png", _sut.Execute("hero.v2.png", NameOutputPath.PixelsSuffix));
    }
}
