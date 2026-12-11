namespace Beacon.PixelSnap.Tests.Commands.Images;

public class NameOutputPathTests
{
    private readonly NameOutputPath _sut = new();

    [Fact]
    public void Replaces_the_extension_with_the_suffix_in_the_same_directory()
    {
        var path = _sut.Execute(inputPath: Path.Combine("src", "Content", "hero.png"), NameOutputPath.PixelsSuffix);

        Assert.Equal(expected: Path.Combine("src", "Content", "hero.pixels.png"), actual: path);
    }

    [Fact]
    public void Names_the_grid_overlay()
    {
        Assert.Equal(expected: "hero.grid.png", actual: _sut.Execute(inputPath: "hero.png", NameOutputPath.GridSuffix));
    }

    [Fact]
    public void Keeps_dots_inside_the_name()
    {
        Assert.Equal(
            expected: "hero.v2.pixels.png",
            actual: _sut.Execute(inputPath: "hero.v2.png", NameOutputPath.PixelsSuffix)
        );
    }
}
