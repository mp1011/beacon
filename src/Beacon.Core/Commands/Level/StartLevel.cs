namespace Beacon.Core.Commands.Level;

/// <summary>Starts the freshly parsed level: spawns the actors, centres the camera, then traces the Beacon's light.</summary>
public sealed class StartLevel(SpawnActors spawnActors, CenterCameraOnPlayer centerCameraOnPlayer, TraceBeaconLight traceBeaconLight)
{
    public void Execute()
    {
        spawnActors.Execute();
        centerCameraOnPlayer.Execute();
        traceBeaconLight.Execute();
    }
}
