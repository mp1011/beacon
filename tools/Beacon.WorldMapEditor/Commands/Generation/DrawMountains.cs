namespace Beacon.WorldMapEditor.Commands.Generation;

/// <summary>
/// Draws the mountain list. A center closer than the minimum spacing to an earlier peak is drawn again; a mountain
/// that finds no room after <see cref="Attempts"/> draws is left out.
/// </summary>
public sealed class DrawMountains
{
    public const int Attempts = 100;

    public IReadOnlyList<Mountain> Execute(WorldGenerationSettings settings, Random random)
    {
        var mountains = new List<Mountain>();
        for (var i = 0; i < settings.MountainCount; i++)
        {
            for (var attempt = 0; attempt < Attempts; attempt++)
            {
                var center = random.Next(settings.Width);
                if (mountains.All(other => Math.Abs(other.Center - center) >= settings.MountainMinSpacing))
                {
                    mountains.Add(new Mountain(
                        center,
                        Width: Between(random, min: settings.MountainWidthMin, max: settings.MountainWidthMax),
                        Height: Between(random, min: settings.MountainHeightMin, max: settings.MountainHeightMax)
                    ));
                    break;
                }
            }
        }

        return mountains;
    }

    private static double Between(Random random, int min, int max) => min + random.NextDouble() * (max - min);
}
