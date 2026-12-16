namespace Beacon.Core.Commands.World;

/// <summary>Loads and unloads the world's regions around the player (see <see cref="PlaceNearbyRegions"/>).</summary>
public sealed class StreamWorldRegions(Player player, PlaceNearbyRegions placeNearbyRegions)
{
    public void Execute() => placeNearbyRegions.Execute(player.CentreTile);
}
