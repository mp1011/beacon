using Beacon.TileMaker;
using Xunit;

namespace Beacon.TileMaker.Tests;

public class ReferenceImageTests
{
    [Fact]
    public void StageKeepsSlotOrderAndInstructions()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var source = Path.Combine(path1: directory.FullName, path2: "user.png");
            using var user = new Bitmap(width: 3, height: 3);
            user.Save(filename: source, format: System.Drawing.Imaging.ImageFormat.Png);
            var reference = new ReferenceImage(Path: source, Instructions: "palette");
            var staged = ReferenceImage.Stage(directory.FullName, slots: [null, reference, null, null, null]);
            Assert.Single(staged);
            Assert.Equal(expected: "palette", actual: staged[0].Instructions);
            using var copy = new Bitmap(staged[0].Path);
            Assert.Equal(expected: user.Size, actual: copy.Size);
        }
        finally { directory.Delete(recursive: true); }
    }
}
