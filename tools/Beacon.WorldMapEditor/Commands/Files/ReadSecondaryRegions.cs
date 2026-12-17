namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Reads every <c>.secondary</c> file of a folder, in file-name order; a missing folder holds none. A broken file throws
/// <see cref="FormatException"/> naming it.
/// </summary>
public sealed class ReadSecondaryRegions(ReadSecondaryRegion read)
{
    public List<SecondaryRegionTiles> Execute(string folder)
    {
        var regions = new List<SecondaryRegionTiles>();
        if (!Directory.Exists(folder))
        {
            return regions;
        }

        var paths = Directory.GetFiles(folder)
            .Where(path => Path.GetExtension(path).ToLowerInvariant() == ExportSecondaryRegions.Extension)
            .OrderBy(keySelector: path => path, comparer: StringComparer.OrdinalIgnoreCase);
        foreach (var path in paths)
        {
            try
            {
                regions.Add(read.Execute(File.ReadAllBytes(path)));
            }
            catch (FormatException exception)
            {
                throw new FormatException(
                    message: $"{path} cannot be loaded. {exception.Message}",
                    innerException: exception
                );
            }
        }

        return regions;
    }
}
