namespace Beacon.Web.Commands.Input;

/// <summary>
/// While an enemy test map is loaded, turns right alt with R into a request to load it again. The key queries are
/// passed in so this runs without raylib.
/// </summary>
/// <remarks>Either Alt counts, as for the hitbox view: the browser reports Right Alt as LeftAlt.</remarks>
public sealed class RestartEnemyTestFromKeys(InputState input, EnemyTestState state)
{
    public void Execute(Func<KeyboardKey, bool> isDown, Func<KeyboardKey, bool> isPressed)
    {
        if (state.Name is { } name && (isDown(KeyboardKey.RightAlt) || isDown(KeyboardKey.LeftAlt)) && isPressed(KeyboardKey.R))
        {
            input.RequestedEnemyTest = name;
        }
    }
}
