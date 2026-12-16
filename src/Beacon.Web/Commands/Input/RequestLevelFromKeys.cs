namespace Beacon.Web.Commands.Input;

/// <summary>
/// Turns a number key press into a warp request: 0 to the world, 1 to 3 to a test level. A new request replaces a pending
/// one. The key query is passed in so this runs without raylib.
/// </summary>
public sealed class RequestLevelFromKeys(InputState input)
{
    public void Execute(Func<KeyboardKey, bool> isPressed)
    {
        if (isPressed(KeyboardKey.Zero))
        {
            input.WorldRequested = true;
            input.RequestedLevel = null;
        }
        else if (isPressed(KeyboardKey.One))
        {
            Request(1);
        }
        else if (isPressed(KeyboardKey.Two))
        {
            Request(2);
        }
        else if (isPressed(KeyboardKey.Three))
        {
            Request(3);
        }
    }

    private void Request(int level)
    {
        input.RequestedLevel = level;
        input.WorldRequested = false;
    }
}
