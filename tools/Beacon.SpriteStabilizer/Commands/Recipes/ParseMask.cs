namespace Beacon.SpriteStabilizer.Commands.Recipes;

/// <summary>
/// Reads a mask: an object whose keys are rows and whose values are the columns in them, each a number or an inclusive
/// range, columns separated by commas: <c>{ "24": "26-31", "25-28": "3,13-31" }</c>.
/// </summary>
public sealed class ParseMask
{
    /// <param name="mask">The JSON to read.</param>
    /// <param name="owner">What the mask is for, to name in an error.</param>
    /// <param name="width">The width of the frame the mask is in.</param>
    /// <param name="height">The height of the frame the mask is in.</param>
    public IReadOnlySet<PixelPoint> Execute(JsonElement mask, string owner, int width, int height)
    {
        if (mask.ValueKind != JsonValueKind.Object)
        {
            throw new FormatException($"The mask of {owner} needs to be an object of rows, like {{ \"24\": \"26-31\" }}.");
        }

        var points = new HashSet<PixelPoint>();
        foreach (var row in mask.EnumerateObject())
        {
            if (row.Value.ValueKind != JsonValueKind.String)
            {
                throw new FormatException($"Row {row.Name} in the mask of {owner} needs its columns as text, like \"26-31\".");
            }

            var (top, bottom) = ReadSpan(text: row.Name, owner, kind: "row", size: height);
            foreach (var columns in (row.Value.GetString() ?? "").Split(','))
            {
                var (left, right) = ReadSpan(text: columns, owner, kind: "column", size: width);
                points.UnionWith(
                    from y in Enumerable.Range(start: top, count: bottom - top + 1)
                    from x in Enumerable.Range(start: left, count: right - left + 1)
                    select new PixelPoint(x, y));
            }
        }

        return points.Count > 0 ? points : throw new FormatException($"The mask of {owner} is empty.");
    }

    private static (int First, int Last) ReadSpan(string text, string owner, string kind, int size)
    {
        var parts = text.Split('-');
        if (parts.Length > 2 || !TryRead(
            text: parts[0],
            number: out var first
        ) || !TryRead(text: parts[^1], number: out var last) || last < first)
        {
            throw new FormatException(
                $"'{text}' in the mask of {owner} is not a {kind}, or a range of them from low to high.");
        }

        return last < size
            ? (first, last)
            : throw new FormatException(
                $"'{text}' in the mask of {owner} is outside the frame, whose last {kind} is {size - 1}.");
    }

    private static bool TryRead(string text, out int number) => int.TryParse(
        s: text.Trim(),
        NumberStyles.None,
        provider: CultureInfo.InvariantCulture,
        result: out number
    );
}
