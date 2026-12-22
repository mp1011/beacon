namespace Beacon.Core.Commands.Level;

/// <summary>Starts the parsed level, afresh or again: resets and spawns the actors, centres the camera, loads the world regions around the player (a restart may be far from where they died) and sets aside the enemies of the others, places the Beacon's sprite, then lights the active Beacons.</summary>
[ExceedsDependencyLimit("Each step of starting a level is its own command, run in a fixed order.")]
public sealed class StartLevel(
    ResetActors resetActors,
    SpawnActors spawnActors,
    CenterCameraOnPlayer centerCameraOnPlayer,
    PlaceNearbyRegions placeNearbyRegions,
    SetAsideUnloadedEnemies setAsideUnloadedEnemies,
    PlaceBeaconsOnTiles placeBeaconsOnTiles,
    LightActiveBeacons lightActiveBeacons,
    Player player)
{
    public void Execute()
    {
        resetActors.Execute();
        spawnActors.Execute();
        centerCameraOnPlayer.Execute();
        placeNearbyRegions.Execute(player.CentreTile);
        setAsideUnloadedEnemies.Execute();
        placeBeaconsOnTiles.Execute();
        lightActiveBeacons.Execute();
    }
}
