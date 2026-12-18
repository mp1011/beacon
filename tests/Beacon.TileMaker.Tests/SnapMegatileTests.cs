using Beacon.PixelSnap.Composition;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Beacon.TileMaker.Tests;

public class SnapMegatileTests
{
    [Fact]
    public void SamplesTheWholeMegatileAtItsNativeSize()
    {
        using var provider = new ServiceCollection().AddPixelSnap().AddSingleton<SnapMegatile>().BuildServiceProvider();
        var path = Path.GetTempFileName();
        try
        {
            using var source = new Bitmap(width: 64, height: 96);
            using (var graphics = Graphics.FromImage(source))
            {
                graphics.Clear(Color.Red);
                graphics.FillRectangle(brush: Brushes.Blue, x: 32, y: 0, width: 32, height: 96);
            }
            source.Save(filename: path, format: System.Drawing.Imaging.ImageFormat.Png);
            var expected = new Size(width: 32, height: 48);
            using var output = provider.GetRequiredService<SnapMegatile>().Execute(sourcePath: path, expected);
            Assert.Equal(expected, actual: output.Size);
            Assert.Equal(expected: Color.Red.ToArgb(), actual: output.GetPixel(x: 15, y: 47).ToArgb());
            Assert.Equal(expected: Color.Blue.ToArgb(), actual: output.GetPixel(x: 16, y: 47).ToArgb());
        }
        finally
        {
            File.Delete(path);
            File.Delete(Path.ChangeExtension(path, extension: ".pixels.png"));
        }
    }

    [Fact]
    public void ReportsBothSizesWhenDimensionsAreWrong()
    {
        var error = Assert.Throws<InvalidDataException>(() => SnapMegatile.Validate(
            actual: new Size(width: 48, height: 32),
            expected: new Size(width: 32, height: 48)
        ));
        Assert.Contains(expectedSubstring: "32×48", actualString: error.Message);
        Assert.Contains(expectedSubstring: "48×32", actualString: error.Message);
    }
}


