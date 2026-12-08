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
        var animations = document.Animations.ToList();
        for (var a = 0; a < animations.Count; a++)
        {
            Line(json, 1, $"{JsonSerializer.Serialize(animations[a].Key)}:");
            Line(json, 1, "[");
            var variants = animations[a].Value;
            for (var v = 0; v < variants.Count; v++)
            {
                Line(json, 2, "[");
                for (var f = 0; f < variants[v].Count; f++)
                {
                    var frame = variants[v][f];
                    Line(json, 3, "{");
                    Line(json, 4, $"\"region\": \"{Numbers(frame.Region)}\",");
                    Line(json, 4, $"\"hitbox\": \"{Numbers(frame.Hitbox)}\",");
                    Line(json, 4, $"\"origin\": \"{frame.Origin.X},{frame.Origin.Y}\"");
                    Line(json, 3, f < variants[v].Count - 1 ? "}," : "}");
                }

                Line(json, 2, v < variants.Count - 1 ? "]," : "]");
            }

            Line(json, 1, a < animations.Count - 1 ? "]," : "]");
        }

        Line(json, 0, "}");
        return json.ToString();
    }

    private static void Line(StringBuilder json, int depth, string text) =>
        json.Append(' ', depth * 4).Append(text).Append('\n');

    private static string Numbers(PixelRect rect) => $"{rect.X},{rect.Y},{rect.Width},{rect.Height}";
}
