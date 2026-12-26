namespace Beacon.DevServer.Tests.Commands;

/// <summary>Runs the server on a free local port for the length of one test.</summary>
public sealed class BuildDevServerTests : IAsyncLifetime
{
    private readonly TemporaryContent _content = new();
    private readonly string _webRoot = Directory.CreateTempSubdirectory().FullName;
    private readonly HttpClient _client = new();
    private WebApplication? _app;

    public async Task InitializeAsync()
    {
        Directory.CreateDirectory(Path.Combine(_webRoot, path2: "enemy_test", path3: "Orc"));
        File.WriteAllText(path: Path.Combine(_webRoot, path2: "index.html"), contents: "home page");
        File.WriteAllText(path: Path.Combine(_webRoot, path2: "enemy_test/Orc/index.html"), contents: "orc page");
        File.WriteAllText(path: Path.Combine(_webRoot, path2: "data.dat"), contents: "data");
        _app = new BuildDevServer(new PackWorld()).Execute(
            webRoot: _webRoot,
            contentFolder: _content.Folder,
            url: "http://127.0.0.1:0"
        );
        await _app.StartAsync();
        _client.BaseAddress = new Uri(_app.Urls.First());
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        if (_app is not null)
        {
            await _app.DisposeAsync();
        }

        _content.Dispose();
        Directory.Delete(path: _webRoot, recursive: true);
    }

    [Theory]
    [InlineData("/", "home page")]
    [InlineData("/enemy_test/Orc", "orc page")]
    [InlineData("/data.dat", "data")]
    public async Task ServesThePublishedFilesUncached(string path, string expected)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(expected: expected, actual: await response.Content.ReadAsStringAsync());
        Assert.True(response.Headers.CacheControl?.NoStore);
    }

    [Fact]
    public async Task ServesTheWorld()
    {
        var response = await _client.GetAsync("/world");

        Assert.Equal(expected: HttpStatusCode.OK, actual: response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        using var zip = new ZipArchive(stream: await response.Content.ReadAsStreamAsync(), ZipArchiveMode.Read);
        Assert.NotNull(zip.GetEntry("beacons.light"));
    }

    [Fact]
    public async Task AWorldThatCannotBeBakedAnswersWithTheReason()
    {
        _content.Write(name: "World/Regions/home.region", text: "broken");

        var response = await _client.GetAsync("/world");

        Assert.Equal(expected: HttpStatusCode.InternalServerError, actual: response.StatusCode);
        Assert.Contains(expectedSubstring: "home.region", actualString: await response.Content.ReadAsStringAsync());
    }
}
