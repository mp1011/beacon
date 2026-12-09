namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Reads a sprite sheet's JSON: <c>animations</c> maps each name to its <c>cells</c>, a list of variants that are each a list of frames, each frame
/// with a <c>region</c> and <c>hitbox</c> as <c>"X,Y,Width,Height"</c>, an <c>origin</c> as <c>"X,Y"</c> and optionally a
/// <c>secondary_hitbox</c> like the <c>hitbox</c>. The sheet,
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
        var region = ReadNumbers(frame, "region", 4);
        var origin = ReadNumbers(frame, "origin", 2);
        return new SpriteFrame(
            new PixelRect(region[0], region[1], region[2], region[3]),
            ReadRect(frame, "hitbox"),
            new PixelPoint(origin[0], origin[1]),
            ReadDuration(frame))
        {
            SecondaryHitbox = frame.TryGetProperty("secondary_hitbox", out _) ? ReadRect(frame, "secondary_hitbox") : null,
        };
    }

    private static PixelRect ReadRect(JsonElement frame, string property)
    {
        var numbers = ReadNumbers(frame, property, 4);
        return new PixelRect(numbers[0], numbers[1], numbers[2], numbers[3]);
    }

    private static int? ReadDuration(JsonElement owner)
    {
        if (!owner.TryGetProperty("duration", out var value))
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
        var parts = text.Split(',', StringSplitOptions.TrimEntries);
        if (parts.Length != count)
        {
            throw new FormatException($"Sprite frame {property} '{text}' needs {count} comma-separated numbers.");
        }

        return parts.Select(int.Parse).ToArray();
    }
}
