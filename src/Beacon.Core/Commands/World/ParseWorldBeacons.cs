namespace Beacon.Core.Commands.World;

/// <summary>
/// Reads <c>beacons.json</c>, in file order. Throws <see cref="FormatException"/> for a file that is not a list of tiles,
/// or holds anything but <c>beacons</c>, which a save would lose.
/// </summary>
public sealed class ParseWorldBeacons
{
    public List<TileCoordinate> Execute(string json)
    {
        using var file = Read(json);
        var root = file.RootElement;
        if (root.ValueKind != JsonValueKind.Object
            || root.EnumerateObject().Select(property => property.Name).ToList() is not ["beacons"]
            || root.GetProperty("beacons").ValueKind != JsonValueKind.Array)
        {
            throw new FormatException("The file must hold a list \"beacons\" and nothing else.");
        }

        return root.GetProperty("beacons").EnumerateArray().Select(Tile).ToList();
    }

    private static JsonDocument Read(string json)
    {
        try
        {
            return JsonDocument.Parse(json);
        }
        catch (JsonException exception)
        {
            throw new FormatException(message: $"The file is not JSON: {exception.Message}", innerException: exception);
        }
    }

    private static TileCoordinate Tile(JsonElement beacon)
    {
        var parts = beacon.ValueKind == JsonValueKind.String ? beacon.GetString()!.Split(',') : [];
        if (parts.Length == 2
            && int.TryParse(s: parts[0], provider: CultureInfo.InvariantCulture, result: out var x)
            && int.TryParse(s: parts[1], provider: CultureInfo.InvariantCulture, result: out var y))
        {
            return new TileCoordinate(x, y);
        }

        throw new FormatException($"Beacon {beacon.GetRawText()} must be \"X,Y\" in whole tiles.");
    }
}
