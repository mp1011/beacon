namespace Beacon.Core.Commands.Hud;

/// <summary>Steps the player's health and light count by the same amount, each kept within its own limits.</summary>
public sealed class AdjustPlayerVitals(PlayerVitals vitals)
{
    public void Execute(int change)
    {
        vitals.ChangeHealth(change);
        vitals.Lights = Math.Clamp(value: vitals.Lights + change, min: 0, max: PlayerVitals.MaxLights);
    }
}
