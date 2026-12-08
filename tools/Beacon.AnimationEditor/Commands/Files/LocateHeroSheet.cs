namespace Beacon.AnimationEditor.Commands.Files;

/// <summary>
/// Finds <c>src/Content/hero.pixels.json</c> in the repository above a directory (the one holding Beacon.slnx). The
/// first version of the editor edits only this sheet.
/// </summary>
public sealed class LocateHeroSheet
{
    public string Execute(string startDirectory)
    {
        for (var directory = new DirectoryInfo(startDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Beacon.slnx")))
            {
                var path = Path.Combine(directory.FullName, "src", "Content", "hero.pixels.json");
                if (File.Exists(path))
                {
                    return path;
                }
            }
        }

        throw new FileNotFoundException($"No repository with src/Content/hero.pixels.json is above {startDirectory}.");
    }
}
