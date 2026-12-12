namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Transforms a colour into the heat map of a hurt flash: its brightness alone picks a colour along
/// <see cref="Ramp"/>, from the first (black) to the last (white). Alpha is kept.
/// </summary>
public sealed class MapHeatColor
{
    /// <summary>The colours of the heat map, evenly spaced from darkest to brightest.</summary>
    public static IReadOnlyList<Color> Ramp { get; } =
    [
        new(r: 70, g: 0, b: 20, a: 255),
        new(r: 200, g: 30, b: 0, a: 255),
        new(r: 255, g: 140, b: 0, a: 255),
        new(r: 255, g: 245, b: 180, a: 255),
    ];

    public Color Execute(Color color)
    {
        // Perceived brightness (Rec. 601 weights), 0 to 1.
        var brightness = (0.299f * color.R + 0.587f * color.G + 0.114f * color.B) / 255f;
        var along = Math.Clamp(value: brightness, min: 0f, max: 1f) * (Ramp.Count - 1);
        var index = Math.Min(val1: (int)along, val2: Ramp.Count - 2);
        var mix = along - index;
        var from = Ramp[index];
        var to = Ramp[index + 1];
        return new Color(
            r: Mix(from.R, to: to.R, amount: mix),
            g: Mix(from.G, to: to.G, amount: mix),
            b: Mix(from.B, to: to.B, amount: mix),
            color.A
        );
    }

    private static byte Mix(byte from, byte to, float amount) => (byte)MathF.Round(from + (to - from) * amount);
}
