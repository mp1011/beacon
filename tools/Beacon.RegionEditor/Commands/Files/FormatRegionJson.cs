namespace Beacon.RegionEditor.Commands.Files;

/// <summary>
/// Writes a region sheet's JSON in the layout of the shipped file (LF, four-space indent, one region a line), so an
/// unedited save changes nothing and an edit shows as a small diff.
/// </summary>
public sealed class FormatRegionJson
{
    public string Execute(RegionDocument document)
    {
        var lines = document.Regions.Select(region =>
            $"        {JsonSerializer.Serialize(region.Name)}: \"{Numbers(region.Rect)}\"");
        var body = string.Join(separator: ",\n", values: lines);
        return $"{{\n    \"regions\": {{\n{body}{(body.Length > 0 ? "\n" : "")}    }}\n}}\n";
    }

    private static string Numbers(PixelRect rect) => $"{rect.X},{rect.Y},{rect.Width},{rect.Height}";
}
