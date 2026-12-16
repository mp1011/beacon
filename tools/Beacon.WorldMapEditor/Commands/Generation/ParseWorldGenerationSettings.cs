namespace Beacon.WorldMapEditor.Commands.Generation;

/// <summary>
/// Reads <c>world_generation.json</c>. A missing or non-numeric field, a fraction where a whole number belongs, or a
/// value that breaks a rule is a <see cref="FormatException"/>.
/// </summary>
public sealed class ParseWorldGenerationSettings(ValidateWorldGenerationSettings validate)
{
    public WorldGenerationSettings Execute(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                throw new FormatException("World generation settings must be a JSON object.");
            }

            var settings = Read(root);
            return validate.Execute(settings) is { } rule
                ? throw new FormatException($"World generation settings: {rule}.")
                : settings;
        }
        catch (JsonException exception)
        {
            throw new FormatException(
                message: $"World generation settings are not valid JSON: {exception.Message}",
                innerException: exception
            );
        }
    }

    private static WorldGenerationSettings Read(JsonElement root) => new(
        Seed: Whole(root, name: "seed"),
        Width: Whole(root, name: "width"),
        TopY: Whole(root, name: "topY"),
        BottomY: Whole(root, name: "bottomY"),
        MinSurfaceY: Whole(root, name: "minSurfaceY"),
        MaxSurfaceY: Whole(root, name: "maxSurfaceY"),
        SeaFloorY: Whole(root, name: "seaFloorY"),
        MountainCount: Whole(root, name: "mountainCount"),
        MountainMinSpacing: Whole(root, name: "mountainMinSpacing"),
        MountainWidthMin: Whole(root, name: "mountainWidthMin"),
        MountainWidthMax: Whole(root, name: "mountainWidthMax"),
        MountainHeightMin: Whole(root, name: "mountainHeightMin"),
        MountainHeightMax: Whole(root, name: "mountainHeightMax"),
        PeakSharpness: Number(root, name: "peakSharpness"),
        RoughnessAmplitude: Number(root, name: "roughnessAmplitude"),
        RoughnessWavelength: Number(root, name: "roughnessWavelength"),
        RoughnessOctaves: Whole(root, name: "roughnessOctaves"),
        MaxStep: Whole(root, name: "maxStep")
    );

    private static JsonElement Field(JsonElement root, string name) =>
        root.TryGetProperty(propertyName: name, value: out var value) && value.ValueKind == JsonValueKind.Number
            ? value
            : throw new FormatException($"World generation '{name}' must be a number.");

    private static int Whole(JsonElement root, string name) =>
        Field(root, name).TryGetInt32(out var value)
            ? value
            : throw new FormatException($"World generation '{name}' must be a whole number.");

    private static double Number(JsonElement root, string name) =>
        Field(root, name).TryGetDouble(out var value) && double.IsFinite(value)
            ? value
            : throw new FormatException($"World generation '{name}' is out of range.");
}
