namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>Finds <c>src/Content</c> in the repository above a directory (the one holding Beacon.slnx).</summary>
public sealed class LocateContentFolder
{
    public string Execute(string startDirectory)
    {
        for (var directory = new DirectoryInfo(startDirectory); directory is not null; directory = directory.Parent)
        {
            var path = Path.Combine(directory.FullName, path2: "src", path3: "Content");
            if (File.Exists(Path.Combine(directory.FullName, path2: "Beacon.slnx")) && Directory.Exists(path))
            {
                return path;
            }
        }

        throw new DirectoryNotFoundException($"No repository with src/Content is above {startDirectory}.");
    }
}
