namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// The text the hitbox view shows, in world pixels: none while it is off; otherwise each enemy's current stamina and its
/// true limit (<c>current/limit</c>), anchored by its bottom centre just above its own box.
/// </summary>
public sealed class ListHitboxViewLabels(DiagnosticsState diagnostics, EnemyRoster roster)
{
    /// <summary>Pixels between the label's bottom and the box's top.</summary>
    public const int Gap = 2;

    public IReadOnlyList<(string Text, PixelPoint Anchor)> Execute()
    {
        var labels = new List<(string Text, PixelPoint Anchor)>();
        if (!diagnostics.ShowHitboxes)
        {
            return labels;
        }

        foreach (var enemy in roster.All)
        {
            labels.Add((
                $"{enemy.Stamina}/{enemy.StaminaLimit}",
                new PixelPoint(X: enemy.BoxCentreX, Y: enemy.BoxTop - Gap)
            ));
        }

        return labels;
    }
}
