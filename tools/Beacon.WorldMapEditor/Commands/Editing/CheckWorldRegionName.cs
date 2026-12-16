namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Why a name cannot be given to the region at <c>index</c> (-1 for a new one), or null if it can. Names become file
/// names, so they hold only lowercase letters, digits and <c>_</c>, are not a name Windows reserves for a device, and no
/// two regions share one.
/// </summary>
public sealed class CheckWorldRegionName
{
    public string? Execute(IReadOnlyList<WorldRegion> regions, string name, int index)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "A region needs a name.";
        }

        if (!name.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '_'))
        {
            return $"'{name}' is not a region name: use only lowercase letters, digits and _.";
        }

        if (IsDevice(name))
        {
            return $"'{name}' is a device name in Windows, so no file can have it.";
        }

        var taken = regions.Where((region, other) => other != index && region.Name == name).Any();
        return taken ? $"There is already a region named '{name}'." : null;
    }

    private static bool IsDevice(string name) =>
        name is "con" or "prn" or "aux" or "nul"
        || (name.Length == 4 && name[..3] is "com" or "lpt" && char.IsAsciiDigit(name[3]));
}
