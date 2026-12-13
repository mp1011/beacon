namespace Beacon.Web.Commands.Input;

/// <summary>
/// Alt + minus or plus (the <c>=</c> key or the keypad) steps the player's health and lights down or up. The key queries
/// are passed in so this runs without raylib.
/// </summary>
/// <remarks>Either Alt counts, for the reason given on <see cref="ToggleHitboxViewFromKeys"/>.</remarks>
public sealed class AdjustVitalsFromKeys(AdjustPlayerVitals adjustPlayerVitals)
{
    public void Execute(Func<KeyboardKey, bool> isDown, Func<KeyboardKey, bool> isPressed)
    {
        if (!isDown(KeyboardKey.RightAlt) && !isDown(KeyboardKey.LeftAlt))
        {
            return;
        }

        if (isPressed(KeyboardKey.Minus) || isPressed(KeyboardKey.KpSubtract))
        {
            adjustPlayerVitals.Execute(change: -1);
        }
        else if (isPressed(KeyboardKey.Equal) || isPressed(KeyboardKey.KpAdd))
        {
            adjustPlayerVitals.Execute(change: 1);
        }
    }
}
