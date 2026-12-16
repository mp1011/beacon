namespace Beacon.Web.Commands.Level;

/// <summary>Loads the world or the level the player asked for, if any, and consumes the request.</summary>
public sealed class WarpToRequestedLevel(InputState input, LoadLevel loadLevel, LoadWorld loadWorld)
{
    public void Execute()
    {
        if (input.WorldRequested)
        {
            input.WorldRequested = false;
            loadWorld.Execute();
        }
        else if (input.RequestedLevel is { } number)
        {
            input.RequestedLevel = null;
            loadLevel.Execute(number);
        }
    }
}
