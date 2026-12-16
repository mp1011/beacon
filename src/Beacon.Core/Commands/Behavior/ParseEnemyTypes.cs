namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Reads <c>enemies.json</c> (<c>{ "types": [ { "name", "kind", "stats", "sheet", "image", "marker", "colour" } ] }</c>,
/// the colour as six hex digits, RRGGBB) into the <see cref="EnemyTypeRegistry"/>. Throws <see cref="FormatException"/>,
/// naming the entry, for an unknown kind, a repeated name, a marker or colour that another type or the level format
/// already uses, or a missing or malformed field.
/// </summary>
public sealed class ParseEnemyTypes(EnemyTypeRegistry registry)
{
    private const string ReservedMarkers = "#.PBb";

    // Wall, empty, player start, active Beacon and inactive Beacon: see the level parsers.
    private static readonly int[] ReservedColours = [0x800000, 0x000000, 0x008000, 0x808000, 0x404000];

    public void Execute(string json)
    {
        using var document = JsonDocument.Parse(json);
        var types = new List<EnemyTypeDefinition>();
        foreach (var entry in document.RootElement.GetProperty("types").EnumerateArray())
        {
            var name = ReadString(entry: entry, name: "name", owner: "an entry");
            var type = new EnemyTypeDefinition(
                Name: name,
                Kind: ReadString(entry: entry, name: "kind", owner: name),
                StatsFile: ReadString(entry: entry, name: "stats", owner: name),
                SheetFile: ReadString(entry: entry, name: "sheet", owner: name),
                ImageFile: ReadString(entry: entry, name: "image", owner: name),
                Marker: ReadMarker(entry: entry, owner: name),
                Colour: ReadColour(entry: entry, owner: name)
            );
            Validate(type: type, earlier: types);
            types.Add(type);
        }

        registry.Types = types;
    }

    private static void Validate(EnemyTypeDefinition type, List<EnemyTypeDefinition> earlier)
    {
        var name = type.Name;
        if (!EnemyKinds.All.Contains(type.Kind))
        {
            throw new FormatException($"Enemy type '{name}' has an unknown kind '{type.Kind}'.");
        }

        if (earlier.Any(other => other.Name == name))
        {
            throw new FormatException($"Enemy type '{name}' is defined twice.");
        }

        if (ReservedMarkers.Contains(type.Marker) || earlier.Any(other => other.Marker == type.Marker))
        {
            throw new FormatException($"Enemy type '{name}' uses marker '{type.Marker}', which is already taken.");
        }

        if (ReservedColours.Contains(type.Colour) || earlier.Any(other => other.Colour == type.Colour))
        {
            throw new FormatException($"Enemy type '{name}' uses colour #{type.Colour:X6}, which is already taken.");
        }
    }

    private static string ReadString(JsonElement entry, string name, string owner) =>
        entry.TryGetProperty(propertyName: name, value: out var value) && value.ValueKind == JsonValueKind.String
        && !string.IsNullOrWhiteSpace(value.GetString())
            ? value.GetString()!
            : throw new FormatException($"Enemy type '{owner}' needs a '{name}'.");

    private static char ReadMarker(JsonElement entry, string owner)
    {
        var marker = ReadString(entry: entry, name: "marker", owner: owner);
        return marker.Length == 1
            ? marker[0]
            : throw new FormatException($"Enemy type '{owner}' needs a one character 'marker' ('{marker}').");
    }

    private static int ReadColour(JsonElement entry, string owner)
    {
        var colour = ReadString(entry: entry, name: "colour", owner: owner).TrimStart('#');
        var valid = int.TryParse(
            s: colour,
            style: NumberStyles.HexNumber,
            provider: CultureInfo.InvariantCulture,
            result: out var value
        );
        return valid && colour.Length == 6
            ? value
            : throw new FormatException($"Enemy type '{owner}' needs a 'colour' of six hex digits ('{colour}').");
    }
}
