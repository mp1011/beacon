namespace Beacon.Web.Commands.Input;

/// <summary>
/// Turns a number key press into a level warp request. The key query is passed in so this runs without raylib.
/// </summary>
public sealed class RequestLevelFromKeys(InputState input)
{
    public void Execute(Func<KeyboardKey, bool> isPressed)
    {
        if (isPressed(KeyboardKey.One))
        {
            input.RequestedLevel = 1;
        }
        else if (isPressed(KeyboardKey.Two))
        {
            input.RequestedLevel = 2;
        }
        else if (isPressed(KeyboardKey.Three))
        {
            input.RequestedLevel = 3;
        }
    }
}
