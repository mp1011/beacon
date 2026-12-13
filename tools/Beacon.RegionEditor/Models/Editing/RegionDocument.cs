namespace Beacon.RegionEditor.Models.Editing;

/// <summary>A region sheet's JSON as the editor holds it: the regions in file order, replaced in place as edited.</summary>
public sealed class RegionDocument(string path, List<NamedRegion> regions)
{
    public static RegionDocument Empty { get; } = new(path: "", regions: []);

    /// <summary>The JSON file it was read from and is saved to.</summary>
    public string Path { get; } = path;

    public List<NamedRegion> Regions { get; } = regions;
}
