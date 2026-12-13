namespace Beacon.RegionEditor.Commands.Files;

/// <summary>Finds <c>src/Content/hud.pixels.json</c> in the repository above a directory (the one holding Beacon.slnx).</summary>
public sealed class LocateHudSheet
{
    public string Execute(string startDirectory)
    {
        for (var directory = new DirectoryInfo(startDirectory); directory is not null; directory = directory.Parent)
        {
            var path = Path.Combine(directory.FullName, "src", "Content", "hud.pixels.json");
            if (File.Exists(Path.Combine(directory.FullName, "Beacon.slnx")) && File.Exists(path))
            {
                return path;
            }
        }

        throw new FileNotFoundException($"No repository with src/Content/hud.pixels.json is above {startDirectory}.");
    }
}
