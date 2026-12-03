using Beacon.Core.Models.Input;
using Raylib_cs;

namespace Beacon.Web.Commands.Input;

/// <summary>Copies raylib key state into the Core input Model.</summary>
public sealed class ReadKeyboardInput(InputState input)
{
    public void Execute()
    {
        input.LeftHeld = Raylib.IsKeyDown(KeyboardKey.Left);
        input.RightHeld = Raylib.IsKeyDown(KeyboardKey.Right);
        // Latched, not assigned: a frame may run no simulation step, and the press must survive until one does.
        input.JumpPressed |= Raylib.IsKeyPressed(KeyboardKey.Space);
    }
}
