namespace Beacon.SpriteStabilizer.Commands.Recipes;

/// <summary>Reads a recipe object's fields by name, refusing one that is not known, so that a typo is not ignored.</summary>
public sealed class ReadRecipeFields
{
    public IReadOnlyDictionary<string, JsonElement> Execute(
        JsonElement element,
        string owner,
        string[] required,
        string[] optional)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw new FormatException($"{owner} needs to be an object.");
        }

        var fields = new Dictionary<string, JsonElement>();
        foreach (var field in element.EnumerateObject())
        {
            if (!required.Contains(field.Name) && !optional.Contains(field.Name))
            {
                var known = string.Join(separator: ", ", values: required.Concat(optional));
                throw new FormatException($"{owner} has an unknown field '{field.Name}'. It can have: {known}.");
            }

            fields[field.Name] = field.Value;
        }

        return required.FirstOrDefault(name => !fields.ContainsKey(name)) is { } missing
            ? throw new FormatException($"{owner} has no '{missing}'.")
            : fields;
    }
}
