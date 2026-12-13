namespace Beacon.RegionEditor.Commands.Editing;

/// <summary>
/// Why a name cannot be given to the region at <c>index</c> (-1 for a new one), or null if it can: names are not blank
/// and no two regions share one.
/// </summary>
public sealed class CheckRegionName
{
    public string? Execute(RegionDocument document, string name, int index)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "A region needs a name.";
        }

        var other = document.Regions.FindIndex(region => region.Name == name);
        return other >= 0 && other != index ? $"There is already a region named '{name}'." : null;
    }
}
