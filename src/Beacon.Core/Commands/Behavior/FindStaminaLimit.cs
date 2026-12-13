namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// A tile's Stamina Limit: the first band whose bound reaches the tile's light distance, or the last band beyond every
/// bound. Without bands nothing is limited (<see cref="int.MaxValue"/>).
/// </summary>
public sealed class FindStaminaLimit(StaminaBands staminaBands, MeasureLightDistance measureLightDistance)
{
    public int Execute(TileCoordinate tile)
    {
        var bands = staminaBands.Bands;
        if (bands.Count == 0)
        {
            return int.MaxValue;
        }

        var distance = measureLightDistance.Execute(tile);
        var band = bands.FirstOrDefault(band => band.UpToDistance is not { } bound || distance <= bound) ?? bands[^1];
        return band.Limit;
    }
}
