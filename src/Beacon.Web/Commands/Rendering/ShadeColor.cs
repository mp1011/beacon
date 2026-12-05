namespace Beacon.Web.Commands.Rendering;

/// <summary>Darkens a colour by a light brightness: 1 keeps it, 0 makes it black. Alpha is kept.</summary>
public sealed class ShadeColor
{
    public Color Execute(Color color, float brightness)
    {
        var scale = Math.Clamp(brightness, 0f, 1f);
        return new Color(Scale(color.R, scale), Scale(color.G, scale), Scale(color.B, scale), color.A);
    }

    private static byte Scale(byte channel, float scale) => (byte)MathF.Round(channel * scale);
}
