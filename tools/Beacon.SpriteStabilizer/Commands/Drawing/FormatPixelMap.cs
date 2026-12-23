namespace Beacon.SpriteStabilizer.Commands.Drawing;

/// <summary>
/// Writes an animation's frames as text, a letter per color with rulers, to read a mask's rows and columns from. A color
/// has the same letter in every frame, from dark to light; the legend gives its value for a recipe's fixes.
/// </summary>
public sealed class FormatPixelMap
{
    private const string Letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    public string Execute(AnimationFrames animation, IReadOnlyList<RgbaImage> images)
    {
        var counts = images.SelectMany(image => image.Pixels).Where(pixel => pixel.A != 0).CountBy(pixel => pixel)
            .OrderBy(color => color.Key.R + color.Key.G + color.Key.B)
            .ThenBy(color => (color.Key.R, color.Key.G, color.Key.B, color.Key.A))
            .ToList();
        // Past the single letters, every color gets two, so that columns stay even.
        var wide = counts.Count > Letters.Length;
        var names = counts.Select((color, index) => (color.Key, Name: NameOf(index, wide)))
            .ToDictionary(keySelector: color => color.Key, elementSelector: color => color.Name);

        var text = new StringBuilder();
        text.AppendLine($"{animation.Name}: {images.Count} frames, {counts.Count} colors. '.' is transparent.");
        foreach (var (color, count) in counts)
        {
            text.AppendLine($"{names[color]} #{color.R:x2}{color.G:x2}{color.B:x2} {count} px");
        }

        for (var i = 0; i < images.Count; i++)
        {
            AppendFrame(text, animation, images[i], names, index: i, empty: wide ? ".." : ".");
        }

        return text.ToString();
    }

    private static string NameOf(int index, bool wide) =>
        wide ? $"{Letters[index / Letters.Length]}{Letters[index % Letters.Length]}" : $"{Letters[index]}";

    private static void AppendFrame(
        StringBuilder text,
        AnimationFrames animation,
        RgbaImage image,
        Dictionary<Rgba, string> names,
        int index,
        string empty)
    {
        var (region, hitbox, origin) =
            (animation.Frames[index].Region, animation.Frames[index].Hitbox, animation.Frames[index].Origin);
        text.AppendLine();
        text.AppendLine(
            $"frame {index}: region {region.X},{region.Y},{region.Width},{region.Height} "
            + $"origin {origin.X},{origin.Y} hitbox {hitbox.X},{hitbox.Y},{hitbox.Width},{hitbox.Height} "
            + $"shown {animation.Durations[index]} steps");
        AppendRuler(text, image.Width, cell: empty.Length, digitOf: x => x % 10 == 0 ? (char)('0' + x / 10 % 10) : ' ');
        AppendRuler(text, image.Width, cell: empty.Length, digitOf: x => (char)('0' + x % 10));
        for (var y = 0; y < image.Height; y++)
        {
            text.Append($"{y,2} ");
            for (var x = 0; x < image.Width; x++)
            {
                text.Append(image[x, y].A == 0 ? empty : names[image[x, y]]);
            }

            text.AppendLine();
        }
    }

    private static void AppendRuler(StringBuilder text, int width, int cell, Func<int, char> digitOf)
    {
        var digits = Enumerable.Range(start: 0, count: width).Select(x => digitOf(x).ToString().PadRight(cell));
        text.AppendLine(("   " + string.Concat(digits)).TrimEnd());
    }
}
