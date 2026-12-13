namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// When the hitbox view is on, draws the boxes from <see cref="ListHitboxViewBoxes"/>, the player's position (the
/// sprite's origin, between the feet) as a yellow dot, and the labels from <see cref="ListHitboxViewLabels"/> centred on
/// their anchors. Needs an active camera.
/// </summary>
public sealed class DrawHitboxView(
    DiagnosticsState diagnostics,
    Player player,
    ListHitboxViewBoxes listHitboxViewBoxes,
    ListHitboxViewLabels listHitboxViewLabels)
{
    /// <summary>raylib's default font is 10 px tall at its smallest size.</summary>
    private const int FontSize = 10;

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

        foreach (var (text, anchor) in listHitboxViewLabels.Execute())
        {
            var left = anchor.X - Raylib.MeasureText(text, FontSize) / 2;
            var top = anchor.Y - FontSize;
            Raylib.DrawText(text, posX: left + 1, posY: top + 1, FontSize, Color.Black);
            Raylib.DrawText(text, posX: left, posY: top, FontSize, Color.White);
        }
    }
}
