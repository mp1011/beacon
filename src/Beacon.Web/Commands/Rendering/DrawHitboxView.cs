namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// When the hitbox view is on, draws the boxes from <see cref="ListHitboxViewBoxes"/> and the player's position (the
/// sprite's origin, between the feet) as a yellow dot. Needs an active camera.
/// </summary>
public sealed class DrawHitboxView(DiagnosticsState diagnostics, Player player, ListHitboxViewBoxes listHitboxViewBoxes)
{
    public void Execute()
    {
        if (!diagnostics.ShowHitboxes)
        {
            return;
        }

        foreach (var (box, color) in listHitboxViewBoxes.Execute())
        {
            Raylib.DrawRectangle(posX: box.X, posY: box.Y, box.Width, box.Height, color);
        }

        Raylib.DrawCircle(centerX: player.Position.X, centerY: player.Position.Y, radius: 1.5f, Color.Yellow);
    }
}
