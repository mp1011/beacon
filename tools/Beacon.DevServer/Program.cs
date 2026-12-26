namespace Beacon.DevServer;

public static class Program
{
    private const string Url = "http://localhost:8000";

    /// <summary>
    /// Serves the published game of the repository at or above the current folder until stopped. Exit codes: 0 stopped,
    /// 2 no repository or nothing published.
    /// </summary>
    public static int Main()
    {
        if (FindRepository() is not { } repository)
        {
            Console.Error.WriteLine("Run Beacon.DevServer from inside the repository.");
            return 2;
        }

        var webRoot = Path.Combine(repository, "src", "Beacon.Web", "bin", "Release", "net10.0", "publish", "wwwroot");
        if (!Directory.Exists(webRoot))
        {
            Console.Error.WriteLine("Publish the game first: dotnet publish src/Beacon.Web -c Release");
            return 2;
        }

        // ASP0000 warns of building a second container for a web app's services. This one is the tool's own composition
        // root, which the app is built from.
#pragma warning disable ASP0000
        using var provider = new ServiceCollection().AddDevServer().BuildServiceProvider();
#pragma warning restore ASP0000
        var content = Path.Combine(repository, path2: "src", path3: "Content");
        provider.GetRequiredService<BuildDevServer>().Execute(webRoot, contentFolder: content, url: Url).Run();
        return 0;
    }

    private static string? FindRepository()
    {
        for (var folder = new DirectoryInfo(Environment.CurrentDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, path2: "Beacon.slnx")))
            {
                return folder.FullName;
            }
        }

        return null;
    }
}
