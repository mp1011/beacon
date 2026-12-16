namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// A tile's Dark Level and that level's band: the first band whose bound reaches the tile's light distance, or the last
/// band beyond every bound. Without bands it is level 0 with no band.
/// </summary>
public sealed class FindDarkLevel(DarkLevelBands darkLevelBands, MeasureLightDistance measureLightDistance)
{
    public (int Level, DarkLevelBand? Band) Execute(TileCoordinate tile)
    {
        var bands = darkLevelBands.Bands;
        if (bands.Count == 0)
        {
            return (0, null);
        }

        var distance = measureLightDistance.Execute(tile);
        var found = bands.FindIndex(band => band.UpToDistance is not { } bound || distance <= bound);
        var level = found < 0 ? bands.Count - 1 : found;
        return (level, bands[level]);
    }
}
