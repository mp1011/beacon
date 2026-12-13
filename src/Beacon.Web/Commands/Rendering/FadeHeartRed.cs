namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Fades a heart's red toward black in proportion to the hitpoints it is missing. Other colours (outline, highlight,
/// clear) are kept.
/// </summary>
public sealed class FadeHeartRed(ShadeColor shadeColor)
{
    public Color Execute(Color color, int missingHitpoints)
    {
        // The art's cream highlight and navy outline both fail this; only the heart's red passes.
        var isRed = color.R > 2 * color.G && color.R > 2 * color.B;
        var brightness = 1f - (float)missingHitpoints / PlayerVitals.HitpointsPerHeart;
        return isRed ? shadeColor.Execute(color, brightness) : color;
    }
}
