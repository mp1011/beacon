namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Turns a colour's hue around the colour wheel by a fraction of a full turn (red to green is a third). Its strongest and
/// weakest channel values, so greys too, and its alpha are kept.
/// </summary>
public sealed class RotateHue
{
    public Color Execute(Color color, float turns)
    {
        int max = Math.Max(val1: color.R, val2: Math.Max(val1: color.G, val2: color.B));
        int min = Math.Min(val1: color.R, val2: Math.Min(val1: color.G, val2: color.B));
        float chroma = max - min;
        if (chroma == 0f)
        {
            return color;
        }

        // The hue in sixths of a turn: 0 red, 2 green, 4 blue.
        var hue = max == color.R ? (color.G - color.B) / chroma
            : max == color.G ? 2f + (color.B - color.R) / chroma
            : 4f + (color.R - color.G) / chroma;
        var turned = hue + turns * 6f;

        return new Color(
            r: Channel(offset: 5f, hue: turned, max, chroma),
            g: Channel(offset: 3f, hue: turned, max, chroma),
            b: Channel(offset: 1f, hue: turned, max, chroma),
            color.A
        );
    }

    // The standard HSV to RGB formula for one channel.
    private static byte Channel(float offset, float hue, int max, float chroma)
    {
        var k = (offset + hue) % 6f;
        if (k < 0f)
        {
            k += 6f;
        }

        var drop = Math.Clamp(value: Math.Min(val1: k, val2: 4f - k), min: 0f, max: 1f);
        return (byte)MathF.Round(max - chroma * drop);
    }
}
