namespace Beacon.Web.Commands.Input;

/// <summary>Copies raylib key state into the Core input Model, and toggles developer overlays.</summary>
public sealed class ReadKeyboardInput(
    InputState input,
    RequestLevelFromKeys requestLevelFromKeys,
    ToggleHitboxViewFromKeys toggleHitboxViewFromKeys)
{
    public void Execute()
    {
        input.LeftHeld = Raylib.IsKeyDown(KeyboardKey.Left);
        input.RightHeld = Raylib.IsKeyDown(KeyboardKey.Right);
        // Latched, not assigned: a frame may run no simulation step, and the press must survive until one does.
        input.JumpPressed |= Raylib.IsKeyPressed(KeyboardKey.Space);
        requestLevelFromKeys.Execute(key => Raylib.IsKeyPressed(key));
        toggleHitboxViewFromKeys.Execute(key => Raylib.IsKeyDown(key), key => Raylib.IsKeyPressed(key));
    }
}
