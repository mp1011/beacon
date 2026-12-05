namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// When the hitbox view is on, draws the player's hitbox as a translucent rectangle and its position (the sprite's
/// origin, the bottom-middle of its frame) as a yellow dot. Needs an active camera.
/// </summary>
public sealed class DrawHitboxView(DiagnosticsState diagnostics, Player player)
{
    private static readonly Color HitboxColor = new(255, 0, 255, 96);

    public void Execute()
    {
        if (!diagnostics.ShowHitboxes)
        {
            return;
        }

        Raylib.DrawRectangle(player.BoxLeft, player.BoxTop, player.Width, player.Height, HitboxColor);
        Raylib.DrawCircle(player.Position.X, player.Position.Y, 1.5f, Color.Yellow);
    }
}
