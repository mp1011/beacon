namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Reads <c>regions.json</c>, in file order. Throws <see cref="FormatException"/> for a file that breaks a region rule,
/// or holds anything but <c>regions</c>, which a save would lose.
/// </summary>
public sealed class ParseWorldRegions(CheckWorldRegionName checkName, CheckWorldRegionPlacement checkPlacement)
{
    public List<WorldRegion> Execute(string json)
    {
        using var file = Read(json);
        var root = file.RootElement;
        if (root.ValueKind != JsonValueKind.Object
            || root.EnumerateObject().Select(property => property.Name).ToList() is not ["regions"]
            || root.GetProperty("regions").ValueKind != JsonValueKind.Object)
        {
            throw new FormatException("The file must hold an object \"regions\" and nothing else.");
        }

        var regions = new List<WorldRegion>();
        foreach (var property in root.GetProperty("regions").EnumerateObject())
        {
            var bounds = Bounds(property);
            var error = checkName.Execute(regions, property.Name, index: -1)
                ?? checkPlacement.Execute(regions, bounds, index: -1);
            if (error is not null)
            {
                throw new FormatException($"Region '{property.Name}': {error}");
            }

            regions.Add(new WorldRegion(property.Name, bounds));
        }

        return regions;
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

    private static Rectangle Bounds(JsonProperty region)
    {
        var parts = region.Value.ValueKind == JsonValueKind.String ? region.Value.GetString()!.Split(',') : [];
        var numbers = new int[4];
        for (var i = 0; i < numbers.Length; i++)
        {
            if (parts.Length != numbers.Length
                || !int.TryParse(s: parts[i], provider: CultureInfo.InvariantCulture, result: out numbers[i]))
            {
                throw new FormatException($"Region '{region.Name}' must be \"X,Y,Width,Height\" in whole tiles.");
            }
        }

        return new Rectangle(x: numbers[0], y: numbers[1], width: numbers[2], height: numbers[3]);
    }
}
