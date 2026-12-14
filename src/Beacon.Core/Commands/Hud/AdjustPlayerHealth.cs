namespace Beacon.Core.Commands.Hud;

/// <summary>Steps the player's health by an amount, kept within 0 and its maximum. Light Charges are not touched.</summary>
public sealed class AdjustPlayerHealth(PlayerVitals vitals)
{
    public void Execute(int change) => vitals.ChangeHealth(change);
}
