namespace Beacon.Core.Commands.Level;

/// <summary>Starts the parsed level, afresh or again: resets and spawns the actors, centres the camera, loads the world regions around the player (a restart may be far from where they died) and sets aside the enemies of the others, places the Beacon's sprite, then lights the active Beacons. Progress kept from before is restored once the actors are spawned, so everything after follows it.</summary>
[ExceedsDependencyLimit("Each step of starting a level is its own command, run in a fixed order.")]
public sealed class StartLevel(
    ResetActors resetActors,
    SpawnActors spawnActors,
    CenterCameraOnPlayer centerCameraOnPlayer,
    PlaceNearbyRegions placeNearbyRegions,
    SetAsideUnloadedEnemies setAsideUnloadedEnemies,
    PlaceBeaconsOnTiles placeBeaconsOnTiles,
    LightActiveBeacons lightActiveBeacons,
    Player player,
    TileMap tileMap,
    PlayerVitals vitals)
{
    public void Execute(KeptProgress? keep = null)
    {
        resetActors.Execute();
        spawnActors.Execute();
        keep?.RestoreTo(player, tileMap, vitals);
        centerCameraOnPlayer.Execute();
        placeNearbyRegions.Execute(player.CentreTile);
        setAsideUnloadedEnemies.Execute();
        placeBeaconsOnTiles.Execute();
        lightActiveBeacons.Execute();
    }
}
