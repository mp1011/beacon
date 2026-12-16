namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>The text of <c>beacons.json</c>: one Beacon's tile a line, in the list's order.</summary>
public sealed class FormatWorldBeacons
{
    public string Execute(IReadOnlyList<TileCoordinate> beacons)
    {
        var lines = beacons.Select(
            beacon => string.Create(provider: CultureInfo.InvariantCulture, handler: $"    \"{beacon.X},{beacon.Y}\"")
        );
        var body = string.Join(separator: ",\n", values: lines);
        return $"{{\n  \"beacons\": [\n{body}{(body.Length > 0 ? "\n" : "")}  ]\n}}\n";
    }
}
