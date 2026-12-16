namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>The text of <c>regions.json</c>: one region a line, in the list's order.</summary>
public sealed class FormatWorldRegions
{
    public string Execute(IReadOnlyList<WorldRegion> regions)
    {
        var lines = regions.Select(region => $"    {JsonSerializer.Serialize(region.Name)}: \"{Numbers(region.Bounds)}\"");
        var body = string.Join(separator: ",\n", values: lines);
        return $"{{\n  \"regions\": {{\n{body}{(body.Length > 0 ? "\n" : "")}  }}\n}}\n";
    }

    private static string Numbers(Rectangle bounds) =>
        string.Create(
            provider: CultureInfo.InvariantCulture,
            handler: $"{bounds.X},{bounds.Y},{bounds.Width},{bounds.Height}"
        );
}
