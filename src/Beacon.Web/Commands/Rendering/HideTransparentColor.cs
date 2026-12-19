namespace Beacon.Web.Commands.Rendering;

/// <summary>Makes <see cref="TileSheet.TransparentColor"/> fully clear and keeps every other colour.</summary>
public sealed class HideTransparentColor
{
    public Color Execute(Color color) =>
        (color.R, color.G, color.B) == TileSheet.TransparentColor ? new Color(r: 0, g: 0, b: 0, a: 0) : color;
}
