namespace Beacon.LightBaker;

public static class Program
{
    /// <summary>
    /// Takes the content folder to bake, or none to find <c>src/Content</c> at or above the current folder. Exit codes: 0
    /// success, 1 the world could not be loaded or the cache written, 2 bad arguments.
    /// </summary>
    public static int Main(string[] args)
    {
        var content = args.Length == 1 ? args[0] : args.Length == 0 ? FindContent() : null;
        if (content is null)
        {
            Console.Error.WriteLine("Usage: Beacon.LightBaker [content folder, by default the repository's src/Content]");
            return 2;
        }

        using var provider = new ServiceCollection().AddBeaconCore().AddLightBaker().BuildServiceProvider();
        try
        {
            var (file, reused, traced, dropped, written, bytes) =
                provider.GetRequiredService<BakeWorldLight>().Execute(content);
            var outcome = written ? "written" : "unchanged";
            Console.WriteLine(
                $"Beacon light: {reused} reused, {traced} traced, {dropped} dropped. {file} {outcome}, {bytes:N0} bytes."
            );
            return 0;
        }
        catch (Exception exception) when (exception is
            FormatException or ArgumentException or IOException or UnauthorizedAccessException)
        {
            // The form MSBuild reads as an error, so that a build shows the message itself. It takes one line.
            Console.Error.WriteLine($"Beacon.LightBaker : error LIGHT001: {exception.Message.ReplaceLineEndings(" ")}");
            return 1;
        }
    }

    private static string? FindContent()
    {
        for (var folder = new DirectoryInfo(Environment.CurrentDirectory); folder is not null; folder = folder.Parent)
        {
            var content = Path.Combine(folder.FullName, path2: "src", path3: "Content");
            if (Directory.Exists(Path.Combine(content, path2: "World")))
            {
                return content;
            }
        }

        return null;
    }
}
