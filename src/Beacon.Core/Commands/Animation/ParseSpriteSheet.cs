namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Reads a sprite sheet's JSON: animation name to variants to frames, each frame with a <c>region</c> and
/// <c>hitbox</c> as <c>"X,Y,Width,Height"</c> and an <c>origin</c> as <c>"X,Y"</c>.
/// </summary>
public sealed class ParseSpriteSheet
{
    public SpriteSheet Execute(string json)
    {
        using var document = JsonDocument.Parse(json);
        var animations = new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>();
        foreach (var animation in document.RootElement.EnumerateObject())
        {
            animations[animation.Name] = animation.Value.EnumerateArray()
                .Select(variant => (IReadOnlyList<SpriteFrame>)variant.EnumerateArray().Select(ReadFrame).ToList())
                .ToList();
        }

        return new SpriteSheet(animations);
    }

    private static SpriteFrame ReadFrame(JsonElement frame)
    {
        var region = ReadNumbers(frame, "region", 4);
        var hitbox = ReadNumbers(frame, "hitbox", 4);
        var origin = ReadNumbers(frame, "origin", 2);
        return new SpriteFrame(
            new PixelRect(region[0], region[1], region[2], region[3]),
            new PixelRect(hitbox[0], hitbox[1], hitbox[2], hitbox[3]),
            new PixelPoint(origin[0], origin[1]));
    }

    private static int[] ReadNumbers(JsonElement frame, string property, int count)
    {
        var text = frame.GetProperty(property).GetString() ?? "";
        var parts = text.Split(',', StringSplitOptions.TrimEntries);
        if (parts.Length != count)
        {
            throw new FormatException($"Sprite frame {property} '{text}' needs {count} comma-separated numbers.");
        }

        return parts.Select(int.Parse).ToArray();
    }
}
