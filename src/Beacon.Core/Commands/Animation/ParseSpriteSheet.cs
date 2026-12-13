namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Reads a sprite sheet's JSON: <c>animations</c> maps each name to its <c>cells</c>, a list of variants that are each a list of frames, each frame
/// with a <c>region</c> and <c>hitbox</c> as <c>"X,Y,Width,Height"</c>, an <c>origin</c> as <c>"X,Y"</c> and optionally a
/// <c>damage_hitbox</c> and a <c>weakspot_hitbox</c>, both like the <c>hitbox</c>. The sheet,
/// an animation and a frame may each have a <c>duration</c> in fixed steps, a positive whole number.
/// </summary>
public sealed class ParseSpriteSheet
{
    public SpriteSheet Execute(string json, string image = "")
    {
        using var document = JsonDocument.Parse(json);
        var animations = new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>();
        var animationDurations = new Dictionary<string, int>();
        foreach (var animation in document.RootElement.GetProperty("animations").EnumerateObject())
        {
            animations[animation.Name] = animation.Value.GetProperty("cells").EnumerateArray()
                .Select(variant => (IReadOnlyList<SpriteFrame>)variant.EnumerateArray().Select(ReadFrame).ToList())
                .ToList();
            if (ReadDuration(animation.Value) is { } duration)
            {
                animationDurations[animation.Name] = duration;
            }
        }

        return new SpriteSheet(animations, image, ReadDuration(document.RootElement), animationDurations);
    }

    private static SpriteFrame ReadFrame(JsonElement frame)
    {
        var region = ReadNumbers(frame, property: "region", count: 4);
        var origin = ReadNumbers(frame, property: "origin", count: 2);
        return new SpriteFrame(
            Region: new PixelRect(X: region[0], Y: region[1], Width: region[2], Height: region[3]),
            Hitbox: ReadRect(frame, property: "hitbox"),
            Origin: new PixelPoint(X: origin[0], Y: origin[1]),
            ReadDuration(frame)
        )
        {
            DamageHitbox = ReadOptionalRect(frame, property: "damage_hitbox"),
            WeakspotHitbox = ReadOptionalRect(frame, property: "weakspot_hitbox"),
        };
    }

    private static PixelRect? ReadOptionalRect(JsonElement frame, string property) =>
        frame.TryGetProperty(propertyName: property, value: out _) ? ReadRect(frame, property) : null;

    private static PixelRect ReadRect(JsonElement frame, string property)
    {
        var numbers = ReadNumbers(frame, property, count: 4);
        return new PixelRect(X: numbers[0], Y: numbers[1], Width: numbers[2], Height: numbers[3]);
    }

    private static int? ReadDuration(JsonElement owner)
    {
        if (!owner.TryGetProperty(propertyName: "duration", out var value))
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var steps) || steps < 1)
        {
            throw new FormatException($"Sprite duration '{value}' needs to be a positive whole number of steps.");
        }

        return steps;
    }

    private static int[] ReadNumbers(JsonElement frame, string property, int count)
    {
        var text = frame.GetProperty(property).GetString() ?? "";
        var parts = text.Split(separator: ',', StringSplitOptions.TrimEntries);
        if (parts.Length != count)
        {
            throw new FormatException($"Sprite frame {property} '{text}' needs {count} comma-separated numbers.");
        }

        return parts.Select(int.Parse).ToArray();
    }
}
