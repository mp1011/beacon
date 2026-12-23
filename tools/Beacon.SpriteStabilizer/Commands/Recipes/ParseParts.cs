namespace Beacon.SpriteStabilizer.Commands.Recipes;

/// <summary>Reads a recipe's parts. A pixel in the masks of several belongs to the last of them.</summary>
public sealed class ParseParts(ReadRecipeFields readRecipeFields, ParseMask parseMask)
{
    public IReadOnlyList<RecipePart> Execute(JsonElement list, IReadOnlyList<SpriteFrame> frames, int keyframe)
    {
        var parts = new List<RecipePart>();
        foreach (var item in list.EnumerateArray())
        {
            var part = ReadPart(item, frames, keyframe, earlier: parts);
            for (var i = 0; i < parts.Count; i++)
            {
                parts[i] = parts[i] with { Mask = parts[i].Mask.Except(part.Mask).ToHashSet() };
            }

            parts.Add(part);
        }

        return parts;
    }

    private RecipePart ReadPart(
        JsonElement item,
        IReadOnlyList<SpriteFrame> frames,
        int keyframe,
        List<RecipePart> earlier)
    {
        var fields = readRecipeFields.Execute(
            element: item,
            owner: $"Part {earlier.Count}",
            required: ["name", "mask", "offsets"],
            optional: ["attached_to"]
        );
        var name = Text(fields["name"]);
        if (earlier.Any(part => part.Name == name))
        {
            throw new FormatException($"Two parts are named '{name}'.");
        }

        var region = frames[keyframe].Region;
        return new RecipePart(
            name,
            Mask: parseMask.Execute(mask: fields["mask"], owner: $"part '{name}'", region.Width, region.Height),
            AttachedTo: fields.TryGetValue(key: "attached_to", value: out var neighbor)
                ? FindNeighbor(name, neighbor: Text(neighbor), earlier)
                : null,
            Offsets: ReadOffsets(list: fields["offsets"], name, frames.Count, keyframe)
        );
    }

    private static int FindNeighbor(string name, string neighbor, List<RecipePart> earlier)
    {
        var index = earlier.FindIndex(part => part.Name == neighbor);
        return index >= 0
            ? index
            : throw new FormatException($"Part '{name}' is attached to '{neighbor}', which is not a part listed before it.");
    }

    private static List<PixelPoint?> ReadOffsets(JsonElement list, string name, int count, int keyframe)
    {
        if (list.ValueKind != JsonValueKind.Array || list.GetArrayLength() != count)
        {
            throw new FormatException($"Part '{name}' needs a list of {count} offsets, one per frame (null: as generated).");
        }

        var offsets = list.EnumerateArray().Select(item => ReadOffset(item, name)).ToList();
        return offsets[keyframe] == new PixelPoint(X: 0, Y: 0)
            ? offsets
            : throw new FormatException($"Part '{name}' needs the offset \"0,0\" on the keyframe, frame {keyframe}.");
    }

    private static PixelPoint? ReadOffset(JsonElement item, string name)
    {
        if (item.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        var text = Text(item);
        return text.Split(',') is [var across, var down] && TryRead(
            text: across,
            number: out var x
        ) && TryRead(text: down, number: out var y)
            ? new PixelPoint(x, y)
            : throw new FormatException($"Part '{name}' has an offset '{text}'; it needs to be \"X,Y\" or null.");
    }

    private static bool TryRead(string text, out int number) => int.TryParse(
        s: text,
        style: NumberStyles.AllowLeadingSign | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite,
        provider: CultureInfo.InvariantCulture,
        result: out number
    );

    private static string Text(JsonElement value) =>
        value.ValueKind == JsonValueKind.String ? value.GetString()! : value.GetRawText();
}
