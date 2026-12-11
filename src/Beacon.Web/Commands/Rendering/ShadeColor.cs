namespace Beacon.Web.Commands.Rendering;

/// <summary>Darkens a colour by a light brightness: 1 keeps it, 0 makes it black. Alpha is kept.</summary>
public sealed class ShadeColor
{
    public Color Execute(Color color, float brightness)
    {
        var scale = Math.Clamp(value: brightness, min: 0f, max: 1f);
        return new Color(
            r: Scale(channel: color.R, scale),
            g: Scale(channel: color.G, scale),
            b: Scale(channel: color.B, scale),
            color.A
        );
    }

    private static byte Scale(byte channel, float scale) => (byte)MathF.Round(channel * scale);
}
