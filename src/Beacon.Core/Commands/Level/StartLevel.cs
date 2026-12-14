namespace Beacon.Core.Commands.Level;

/// <summary>Starts the parsed level, afresh or again: resets and spawns the actors, centres the camera, places the Beacon's sprite, then traces the Beacon's light.</summary>
[ExceedsDependencyLimit("Each step of starting a level is its own command, run in a fixed order.")]
public sealed class StartLevel(
    ResetActors resetActors,
    SpawnActors spawnActors,
    CenterCameraOnPlayer centerCameraOnPlayer,
    PlaceBeaconsOnTiles placeBeaconsOnTiles,
    TraceBeaconLight traceBeaconLight)
{
    public void Execute()
    {
        resetActors.Execute();
        spawnActors.Execute();
        centerCameraOnPlayer.Execute();
        placeBeaconsOnTiles.Execute();
        traceBeaconLight.Execute();
    }
}
