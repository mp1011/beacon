namespace Beacon.PixelSnap.Tests.Commands.Images;

public class SaveRgbaImageTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("pixelsnap-").FullName;

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    [Fact]
    public void A_saved_image_loads_back_pixel_for_pixel()
    {
        var image = new RgbaImage(3, 2);
        image[0, 0] = new Rgba(255, 0, 0, 255);
        image[1, 0] = new Rgba(0, 255, 0, 128);
        image[2, 1] = new Rgba(1, 2, 3, 4);
        var path = Path.Combine(_directory, "round.png");

        new SaveRgbaImage().Execute(image, path);
        var loaded = new LoadRgbaImage().Execute(path);

        Assert.Equal(3, loaded.Width);
        Assert.Equal(2, loaded.Height);
        Assert.Equal(image.Pixels, loaded.Pixels);
    }

    [Fact]
    public void Loading_a_missing_file_throws_FileNotFound()
    {
        Assert.Throws<FileNotFoundException>(() => new LoadRgbaImage().Execute(Path.Combine(_directory, "nope.png")));
    }
}
