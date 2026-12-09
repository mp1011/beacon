namespace Beacon.AnimationEditor.Commands.Files;

/// <summary>
/// Writes a sprite sheet's JSON in the layout of the shipped files (LF, four-space indent, each name and bracket on
/// its own line), so an unedited save changes nothing and an edit shows as a small diff.
/// </summary>
public sealed class FormatAnimationJson
{
    public string Execute(AnimationDocument document)
    {
        var json = new StringBuilder();
        Line(json, 0, "{");
        if (document.Duration is { } sheetDuration)
        {
            Line(json, 1, $"\"duration\": {sheetDuration},");
        }

        Line(json, 1, "\"animations\":");
        Line(json, 1, "{");
        var animations = document.Animations.ToList();
        for (var a = 0; a < animations.Count; a++)
        {
            var (name, variants) = animations[a];
            Line(json, 2, $"{JsonSerializer.Serialize(name)}:");
            Line(json, 2, "{");
            if (document.AnimationDurations.TryGetValue(name, out var animationDuration))
            {
                Line(json, 3, $"\"duration\": {animationDuration},");
            }

            Line(json, 3, "\"cells\":");
            Line(json, 3, "[");
            for (var v = 0; v < variants.Count; v++)
            {
                Line(json, 4, "[");
                for (var f = 0; f < variants[v].Count; f++)
                {
                    WriteFrame(json, variants[v][f], last: f == variants[v].Count - 1);
                }

                Line(json, 4, v < variants.Count - 1 ? "]," : "]");
            }

            Line(json, 3, "]");
            Line(json, 2, a < animations.Count - 1 ? "}," : "}");
        }

        Line(json, 1, "}");
        Line(json, 0, "}");
        return json.ToString();
    }

    private static void WriteFrame(StringBuilder json, SpriteFrame frame, bool last)
    {
        Line(json, 5, "{");
        Line(json, 6, $"\"region\": \"{Numbers(frame.Region)}\",");
        Line(json, 6, $"\"hitbox\": \"{Numbers(frame.Hitbox)}\",");
        if (frame.SecondaryHitbox is { } secondary)
        {
            Line(json, 6, $"\"secondary_hitbox\": \"{Numbers(secondary)}\",");
        }

        var comma = frame.Duration is null ? "" : ",";
        Line(json, 6, $"\"origin\": \"{frame.Origin.X},{frame.Origin.Y}\"{comma}");
        if (frame.Duration is { } duration)
        {
            Line(json, 6, $"\"duration\": {duration}");
        }

        Line(json, 5, last ? "}" : "},");
    }

    private static void Line(StringBuilder json, int depth, string text) =>
        json.Append(' ', depth * 4).Append(text).Append('\n');

    private static string Numbers(PixelRect rect) => $"{rect.X},{rect.Y},{rect.Width},{rect.Height}";
}
