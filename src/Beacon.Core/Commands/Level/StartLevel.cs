namespace Beacon.Core.Commands.Level;

/// <summary>Starts the parsed level, afresh or again: resets and spawns the actors, centres the camera, then traces the Beacon's light.</summary>
public sealed class StartLevel(ResetActors resetActors, SpawnActors spawnActors, CenterCameraOnPlayer centerCameraOnPlayer, TraceBeaconLight traceBeaconLight)
{
    public void Execute()
    {
        resetActors.Execute();
        spawnActors.Execute();
        centerCameraOnPlayer.Execute();
        traceBeaconLight.Execute();
    }
}
