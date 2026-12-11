namespace Beacon.PixelSnap.Tests.Commands.Images;

public class SaveRgbaImageTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("pixelsnap-").FullName;

    public void Dispose() => Directory.Delete(path: _directory, recursive: true);

    [Fact]
    public void A_saved_image_loads_back_pixel_for_pixel()
    {
        var image = new RgbaImage(width: 3, height: 2);
        image[0, 0] = new Rgba(R: 255, G: 0, B: 0, A: 255);
        image[1, 0] = new Rgba(R: 0, G: 255, B: 0, A: 128);
        image[2, 1] = new Rgba(R: 1, G: 2, B: 3, A: 4);
        var path = Path.Combine(_directory, "round.png");

        new SaveRgbaImage().Execute(image, path);
        var loaded = new LoadRgbaImage().Execute(path);

        Assert.Equal(expected: 3, actual: loaded.Width);
        Assert.Equal(expected: 2, actual: loaded.Height);
        Assert.Equal(expected: image.Pixels, actual: loaded.Pixels);
    }

    [Fact]
    public void Loading_a_missing_file_throws_FileNotFound()
    {
        Assert.Throws<FileNotFoundException>(() => new LoadRgbaImage().Execute(Path.Combine(_directory, "nope.png")));
    }
}
