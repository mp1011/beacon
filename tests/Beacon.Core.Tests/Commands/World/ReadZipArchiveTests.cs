using System.IO.Compression;

namespace Beacon.Core.Tests.Commands.World;

public class ReadZipArchiveTests
{
    [Fact]
    public void ReturnsEachEntrysBytesByItsFullName()
    {
        var packed = new MemoryStream();
        using (var zip = new ZipArchive(stream: packed, ZipArchiveMode.Create, leaveOpen: true))
        {
            using var entry = zip.CreateEntry("Regions/home.region").Open();
            entry.Write([1, 2, 3]);
        }

        var files = new ReadZipArchive().Execute(packed.ToArray());

        var file = Assert.Single(files);
        Assert.Equal(expected: "Regions/home.region", actual: file.Key);
        Assert.Equal(expected: [1, 2, 3], actual: file.Value);
    }
}
