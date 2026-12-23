namespace Beacon.SpriteStabilizer.Commands.Recipes;

/// <summary>Reads the recipe of a loaded animation, or null when its sheet has none for it.</summary>
public sealed class LoadRecipe(ParseRecipe parseRecipe)
{
    public StabilizeRecipe? Execute(LoadedAnimation loaded)
    {
        var path = loaded.Files.Recipe;
        if (!File.Exists(path))
        {
            return null;
        }

        var json = File.ReadAllText(path);
        try
        {
            return HasAnimation(json, loaded.Animation.Name)
                ? parseRecipe.Execute(json, loaded.Animation.Name, loaded.Animation.Frames)
                : null;
        }
        catch (Exception e) when (e is FormatException or JsonException)
        {
            throw new FormatException(message: $"{path}: {e.Message}", innerException: e);
        }
    }

    /// <summary>Whether to parse on; anything malformed counts, so that parsing reports it.</summary>
    private static bool HasAnimation(string json, string animation)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.ValueKind != JsonValueKind.Object
            || !document.RootElement.TryGetProperty(propertyName: "animations", value: out var animations)
            || animations.ValueKind != JsonValueKind.Object
            || animations.TryGetProperty(propertyName: animation, value: out _);
    }
}
