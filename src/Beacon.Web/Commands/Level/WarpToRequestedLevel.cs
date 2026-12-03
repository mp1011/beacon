namespace Beacon.Web.Commands.Level;

/// <summary>Loads the level the player asked for, if any, and consumes the request.</summary>
public sealed class WarpToRequestedLevel(InputState input, LoadLevel loadLevel)
{
    public void Execute()
    {
        if (input.RequestedLevel is { } number)
        {
            input.RequestedLevel = null;
            loadLevel.Execute(number);
        }
    }
}
