namespace Beacon.SpriteStabilizer.Commands.Recipes;

/// <summary>
/// Reads one animation's recipe from a sheet's <c>.stabilize.json</c>, checking it against the animation's frames. See
/// <c>agent_docs/deep_dives/sprite_stabilizer.md</c> for the format.
/// </summary>
public sealed class ParseRecipe(ReadRecipeFields readRecipeFields, ParseParts parseParts, ParseMask parseMask)
{
    public StabilizeRecipe Execute(string json, string animation, IReadOnlyList<SpriteFrame> frames)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            var root = readRecipeFields.Execute(
                document.RootElement,
                owner: "The recipe",
                required: ["animations"],
                optional: []
            );
            return root["animations"].TryGetProperty(propertyName: animation, value: out var recipe)
                ? Read(recipe, animation, frames)
                : throw new FormatException(
                    $"The recipe has no animation '{animation}'. It has: {NamesIn(root["animations"])}.");
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException)
        {
            // InvalidOperationException: a value of another JSON kind than the one read.
            throw new FormatException(message: $"The recipe could not be read: {e.Message}", innerException: e);
        }
    }

    private static string NamesIn(JsonElement animations) =>
        string.Join(separator: ", ", values: animations.EnumerateObject().Select(animation => animation.Name));

    private StabilizeRecipe Read(JsonElement recipe, string animation, IReadOnlyList<SpriteFrame> frames)
    {
        var fields = readRecipeFields.Execute(
            element: recipe,
            owner: $"'{animation}'",
            required: ["keyframe"],
            optional: ["parts", "keep", "fixes"]
        );
        var keyframe = ReadFrame(value: fields["keyframe"], owner: "The keyframe", frames.Count);
        return new StabilizeRecipe(
            keyframe,
            Parts: fields.TryGetValue(
                key: "parts",
                value: out var parts
            ) ? parseParts.Execute(list: parts, frames, keyframe) : [],
            Kept: fields.TryGetValue(key: "keep", value: out var keep)
                ? [.. keep.EnumerateArray().Select(item => ReadKept(item, frames, keyframe))]
                : [],
            Fixes: fields.TryGetValue(key: "fixes", value: out var fixes)
                ? [.. fixes.EnumerateArray().Select(item => ReadFix(item, frames))]
                : []
        );
    }

    private KeptArea ReadKept(JsonElement item, IReadOnlyList<SpriteFrame> frames, int keyframe)
    {
        var fields = readRecipeFields.Execute(
            element: item,
            owner: "A kept area",
            required: ["frame", "mask"],
            optional: []
        );
        var frame = ReadFrame(value: fields["frame"], owner: "A kept area's frame", frames.Count);
        if (frame == keyframe)
        {
            throw new FormatException($"A kept area is on frame {frame}, the keyframe, which is already as generated.");
        }

        var region = frames[frame].Region;
        var owner = $"the area kept on frame {frame}";
        return new KeptArea(frame, Mask: parseMask.Execute(mask: fields["mask"], owner, region.Width, region.Height));
    }

    private PixelFix ReadFix(JsonElement item, IReadOnlyList<SpriteFrame> frames)
    {
        var fields = readRecipeFields.Execute(
            element: item,
            owner: "A fix",
            required: ["frame", "at", "color"],
            optional: []
        );
        var frame = ReadFrame(value: fields["frame"], owner: "A fix's frame", frames.Count);
        var region = frames[frame].Region;
        var at = fields["at"].GetString() ?? "";
        if (at.Split(',') is not [var across, var down] || !TryRead(
            text: across,
            number: out var x
        ) || !TryRead(text: down, number: out var y)
            || x >= region.Width || y >= region.Height)
        {
            throw new FormatException(
                $"A fix on frame {frame} is at '{at}'; it needs to be \"X,Y\" inside the {region.Width}x{region.Height} frame.");
        }

        return new PixelFix(frame, At: new PixelPoint(x, y), ReadColor(fields["color"].GetString() ?? ""));
    }

    private static Rgba ReadColor(string text)
    {
        if (text == "transparent")
        {
            return Rgba.Transparent;
        }

        return text.Length == 7 && text[0] == '#' && int.TryParse(
            s: text.AsSpan(1),
            NumberStyles.AllowHexSpecifier,
            provider: CultureInfo.InvariantCulture,
            result: out var rgb
        )
            ? new Rgba(R: (byte)(rgb >> 16), G: (byte)(rgb >> 8), B: (byte)rgb, A: 255)
            : throw new FormatException($"'{text}' is not a color; it needs to be \"#rrggbb\" or \"transparent\".");
    }

    private static int ReadFrame(JsonElement value, string owner, int count) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var frame) && frame >= 0 && frame < count
            ? frame
            : throw new FormatException(
                $"{owner} is {value.GetRawText()}; frames are numbered 0 to {count - 1}.");

    private static bool TryRead(string text, out int number) => int.TryParse(
        s: text.Trim(),
        NumberStyles.None,
        provider: CultureInfo.InvariantCulture,
        result: out number
    );
}
