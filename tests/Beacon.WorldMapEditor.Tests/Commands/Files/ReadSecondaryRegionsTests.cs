namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class ReadSecondaryRegionsTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _folder, recursive: true);

    private string RegionsFolder => Path.Combine(_folder, path2: "World", path3: "Regions");

    private static ReadSecondaryRegions Read() => new(new ReadSecondaryRegion());

    [Fact]
    public void ABrokenFileIsRefusedNamingIt()
    {
        Directory.CreateDirectory(RegionsFolder);
        var path = Path.Combine(RegionsFolder, "bad.secondary");
        File.WriteAllBytes(path, bytes: [1, 2, 3]);

        var error = Assert.Throws<FormatException>(() => Read().Execute(RegionsFolder));

        Assert.Contains(expectedSubstring: path, actualString: error.Message);
    }

    [Fact]
    public void AMissingFolderHoldsNone() => Assert.Empty(Read().Execute(Path.Combine(_folder, path2: "nothing")));
}
