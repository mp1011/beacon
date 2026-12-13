namespace Beacon.Core.Commands.Level;

/// <summary>Restarts the level as soon as the player has no health left. There is no death sequence yet.</summary>
public sealed class RestartLevelOnPlayerDeath(PlayerVitals vitals, StartLevel startLevel)
{
    public void Execute()
    {
        if (vitals.IsDead())
        {
            startLevel.Execute();
        }
    }
}
