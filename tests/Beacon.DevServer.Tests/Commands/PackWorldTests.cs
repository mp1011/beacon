namespace Beacon.DevServer.Tests.Commands;

public sealed class PackWorldTests : IDisposable
{
    private readonly TemporaryContent _content = new();

    public void Dispose() => _content.Dispose();

    private Dictionary<string, byte[]> Pack()
    {
        var packed = new MemoryStream(new PackWorld().Execute(_content.Folder));
        using var zip = new ZipArchive(stream: packed, ZipArchiveMode.Read);
        return zip.Entries.ToDictionary(
            keySelector: entry => entry.FullName,
            elementSelector: entry =>
            {
                using var stream = entry.Open();
                using var bytes = new MemoryStream();
                stream.CopyTo(bytes);
                return bytes.ToArray();
            }
        );
    }

    /// <summary>Loads the light into the world as it is saved now, which throws unless it is current.</summary>
    private void AssertAccepted(byte[] light)
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddLightBaker().BuildServiceProvider();
        provider.GetRequiredService<BakeWorldLight>().Execute(_content.Folder);
        provider.GetRequiredService<LoadLightCache>().Execute(light);
        Assert.NotEmpty(provider.GetRequiredService<LightCache>().Windows);
    }

    [Fact]
    public void HoldsTheWorldsFilesByTheirPathInTheWorldFolder()
    {
        var files = Pack();

        Assert.Equal(
            expected: ["Regions/home.region", "beacons.json", "beacons.light", "regions.json"],
            actual: files.Keys.Order(StringComparer.Ordinal)
        );
        AssertAccepted(files["beacons.light"]);
    }

    [Fact]
    public void HoldsAChangeSavedSinceTheLastPackWithLightForIt()
    {
        var before = Pack();

        _content.WriteHome(new Point(x: 8, y: 5));
        var after = Pack();

        Assert.NotEqual(expected: before["Regions/home.region"], actual: after["Regions/home.region"]);
        Assert.NotEqual(expected: before["beacons.light"], actual: after["beacons.light"]);
        AssertAccepted(after["beacons.light"]);
    }

    [Fact]
    public void HoldsAChangedBeaconList()
    {
        Pack();

        _content.Write(name: "World/beacons.json", text: """{ "beacons": [ "5,5", "12,5" ] }""");
        var after = Pack();

        Assert.Contains(
            expectedSubstring: "12,5",
            actualString: System.Text.Encoding.UTF8.GetString(after["beacons.json"])
        );
        AssertAccepted(after["beacons.light"]);
    }

    [Fact]
    public void ABrokenRegionFileFailsNamingIt()
    {
        _content.Write(name: "World/Regions/home.region", text: "broken");

        var exception = Assert.Throws<FormatException>(() => new PackWorld().Execute(_content.Folder));

        Assert.Contains(expectedSubstring: "home.region", actualString: exception.Message);
    }
}
