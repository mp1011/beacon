namespace Beacon.Web.Commands.Input;

/// <summary>Copies the walk and jump keys into the input Model. The key queries are passed in so this runs without raylib.</summary>
public sealed class ReadMovementKeys(InputState input)
{
    public void Execute(Func<KeyboardKey, bool> isDown, Func<KeyboardKey, bool> isPressed)
    {
        input.LeftHeld = isDown(KeyboardKey.Left);
        input.RightHeld = isDown(KeyboardKey.Right);
        input.JumpHeld = isDown(KeyboardKey.Space);
        // Latched, not assigned: a frame may run no simulation step, and the press must survive until one does.
        input.JumpPressed |= isPressed(KeyboardKey.Space);
        input.AttackPressed |= isPressed(KeyboardKey.A);
    }
}
