namespace Beacon.Web.Commands.Input;

/// <summary>
/// Turns the hitbox view on or off when H is pressed while Right Alt is held. The key queries are passed in so this
/// runs without raylib.
/// </summary>
public sealed class ToggleHitboxViewFromKeys(DiagnosticsState diagnostics)
{
    public void Execute(Func<KeyboardKey, bool> isDown, Func<KeyboardKey, bool> isPressed)
    {
        if (isDown(KeyboardKey.RightAlt) && isPressed(KeyboardKey.H))
        {
            diagnostics.ShowHitboxes = !diagnostics.ShowHitboxes;
        }
    }
}
