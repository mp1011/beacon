namespace Beacon.Web.Commands.Input;

/// <summary>
/// Turns the hitbox view on or off when H is pressed while Right Alt is held. The key queries are passed in so this
/// runs without raylib.
/// </summary>
/// <remarks>
/// Either Alt counts: Emscripten's GLFW maps the DOM Alt key code to LeftAlt whichever side was pressed, so in the
/// browser Right Alt is never reported as RightAlt.
/// </remarks>
public sealed class ToggleHitboxViewFromKeys(DiagnosticsState diagnostics)
{
    public void Execute(Func<KeyboardKey, bool> isDown, Func<KeyboardKey, bool> isPressed)
    {
        var altHeld = isDown(KeyboardKey.RightAlt) || isDown(KeyboardKey.LeftAlt);
        if (altHeld && isPressed(KeyboardKey.H))
        {
            diagnostics.ShowHitboxes = !diagnostics.ShowHitboxes;
        }
    }
}
