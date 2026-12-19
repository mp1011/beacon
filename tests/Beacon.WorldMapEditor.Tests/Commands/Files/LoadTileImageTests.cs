namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class LoadTileImageTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _folder, recursive: true);

    [Fact]
    public void MagentaIsTransparentAndOtherColorsAreKept()
    {
        var path = Path.Combine(_folder, path2: "a.png");
        var near = Color.FromArgb(alpha: 255, red: 254, green: 0, blue: 255);
        using (var sheet = new Bitmap(width: 3, height: 1))
        {
            sheet.SetPixel(x: 0, y: 0, color: Color.FromArgb(alpha: 255, red: 255, green: 0, blue: 255));
            sheet.SetPixel(x: 1, y: 0, color: near);
            sheet.Save(filename: path, format: ImageFormat.Png);
        }

        using var image = new LoadTileImage().Execute(path);

        Assert.Equal(expected: 0, actual: image.GetPixel(x: 0, y: 0).A);
        Assert.Equal(expected: near, actual: image.GetPixel(x: 1, y: 0));
        Assert.Equal(expected: 0, actual: image.GetPixel(x: 2, y: 0).A);

        // Not held open.
        File.Delete(path);
    }
}
