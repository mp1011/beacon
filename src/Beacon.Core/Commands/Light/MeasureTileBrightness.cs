namespace Beacon.Core.Commands.Light;

/// <summary>
/// How brightly a Main Layer tile is lit, from 0 (pure darkness) to 1 (its original colour), fading linearly to 0 at
/// <see cref="LightMap.FalloffRadius"/> of light distance (see <see cref="MeasureLightDistance"/>).
/// </summary>
public sealed class MeasureTileBrightness(MeasureLightDistance measureLightDistance)
{
    public float Execute(TileCoordinate tile) =>
        Math.Clamp(value: 1 - measureLightDistance.Execute(tile) / LightMap.FalloffRadius, min: 0f, max: 1f);
}
