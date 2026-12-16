namespace Beacon.Core.Models.Light;

/// <summary>
/// One Beacon's precomputed light: the key of what it was traced from (see
/// <see cref="Commands.Light.ComputeBeaconLightKey"/>) and its window, which is centred on the Beacon's tile.
/// </summary>
public sealed record CachedBeaconLight(TileCoordinate Tile, byte[] Key, LightWindow Window);
