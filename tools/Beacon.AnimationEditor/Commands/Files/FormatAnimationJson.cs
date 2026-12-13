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
        Line(json, depth: 0, text: "{");
        if (document.Duration is { } sheetDuration)
        {
            Line(json, depth: 1, text: $"\"duration\": {sheetDuration},");
        }

        Line(json, depth: 1, text: "\"animations\":");
        Line(json, depth: 1, text: "{");
        var animations = document.Animations.ToList();
        for (var a = 0; a < animations.Count; a++)
        {
            var (name, variants) = animations[a];
            Line(json, depth: 2, text: $"{JsonSerializer.Serialize(name)}:");
            Line(json, depth: 2, text: "{");
            if (document.AnimationDurations.TryGetValue(key: name, value: out var animationDuration))
            {
                Line(json, depth: 3, text: $"\"duration\": {animationDuration},");
            }

            Line(json, depth: 3, text: "\"cells\":");
            Line(json, depth: 3, text: "[");
            for (var v = 0; v < variants.Count; v++)
            {
                Line(json, depth: 4, text: "[");
                for (var f = 0; f < variants[v].Count; f++)
                {
                    WriteFrame(json, frame: variants[v][f], last: f == variants[v].Count - 1);
                }

                Line(json, depth: 4, text: v < variants.Count - 1 ? "]," : "]");
            }

            Line(json, depth: 3, text: "]");
            Line(json, depth: 2, text: a < animations.Count - 1 ? "}," : "}");
        }

        Line(json, depth: 1, text: "}");
        Line(json, depth: 0, text: "}");
        return json.ToString();
    }

    private static void WriteFrame(StringBuilder json, SpriteFrame frame, bool last)
    {
        Line(json, depth: 5, text: "{");
        Line(json, depth: 6, text: $"\"region\": \"{Numbers(frame.Region)}\",");
        Line(json, depth: 6, text: $"\"hitbox\": \"{Numbers(frame.Hitbox)}\",");
        if (frame.DamageHitbox is { } damage)
        {
            Line(json, depth: 6, text: $"\"damage_hitbox\": \"{Numbers(damage)}\",");
        }

        if (frame.WeakspotHitbox is { } weakspot)
        {
            Line(json, depth: 6, text: $"\"weakspot_hitbox\": \"{Numbers(weakspot)}\",");
        }

        var comma = frame.Duration is null ? "" : ",";
        Line(json, depth: 6, text: $"\"origin\": \"{frame.Origin.X},{frame.Origin.Y}\"{comma}");
        if (frame.Duration is { } duration)
        {
            Line(json, depth: 6, text: $"\"duration\": {duration}");
        }

        Line(json, depth: 5, text: last ? "}" : "},");
    }

    private static void Line(StringBuilder json, int depth, string text) =>
        json.Append(value: ' ', repeatCount: depth * 4).Append(text).Append('\n');

    private static string Numbers(PixelRect rect) => $"{rect.X},{rect.Y},{rect.Width},{rect.Height}";
}
