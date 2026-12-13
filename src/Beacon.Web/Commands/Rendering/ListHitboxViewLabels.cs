namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// The text the hitbox view shows, in world pixels: none while it is off; otherwise the orc's current stamina and its
/// true limit (<c>current/limit</c>), anchored by its bottom centre just above the orc's box.
/// </summary>
public sealed class ListHitboxViewLabels(DiagnosticsState diagnostics, Orc orc)
{
    /// <summary>Pixels between the label's bottom and the box's top.</summary>
    public const int Gap = 2;

    public IReadOnlyList<(string Text, PixelPoint Anchor)> Execute() => diagnostics.ShowHitboxes
        ? [($"{orc.Stamina}/{orc.StaminaLimit}", new PixelPoint(X: orc.BoxCentreX, Y: orc.BoxTop - Gap))]
        : [];
}
