namespace Beacon.WorldMapEditor.Commands.Generation;

/// <summary>
/// The y of the topmost ground tile of every column: mountains over the sea floor, then octaves of value noise, then a
/// clamp to the surface range and a limit on the step between neighbours. Everything random comes from one source
/// seeded with the seed, drawn in a fixed order (mountains, then each octave's lattice).
/// </summary>
public sealed class GenerateWorldSurface(DrawMountains drawMountains)
{
    public int[] Execute(WorldGenerationSettings settings)
    {
        var random = new Random(settings.Seed);
        var mountains = drawMountains.Execute(settings, random);
        var heights = new double[settings.Width];
        for (var x = 0; x < heights.Length; x++)
        {
            heights[x] = settings.SeaFloorY - Lift(mountains, x, settings.PeakSharpness);
        }

        AddRoughness(heights, settings, random);

        var surface = heights
            .Select(y => Math.Clamp(value: (int)Math.Round(y), settings.MinSurfaceY, settings.MaxSurfaceY))
            .ToArray();
        LimitSteps(surface, settings.MaxStep);
        return surface;
    }

    /// <summary>The height of the highest raised-cosine bump over a column, so overlapping peaks do not stack.</summary>
    private static double Lift(IReadOnlyList<Mountain> mountains, int x, double sharpness)
    {
        var lift = 0.0;
        foreach (var mountain in mountains)
        {
            var distance = Math.Abs(x - mountain.Center) / (mountain.Width / 2);
            if (distance < 1)
            {
                var bump = (1 + Math.Cos(distance * Math.PI)) / 2;
                lift = Math.Max(lift, val2: mountain.Height * Math.Pow(x: bump, y: sharpness));
            }
        }

        return lift;
    }

    private static void AddRoughness(double[] heights, WorldGenerationSettings settings, Random random)
    {
        var amplitude = settings.RoughnessAmplitude;
        var wavelength = settings.RoughnessWavelength;

        // A wave shorter than a tile cannot be seen.
        for (var octave = 0; octave < settings.RoughnessOctaves && wavelength >= 1; octave++)
        {
            var lattice = new double[(int)((heights.Length - 1) / wavelength) + 2];
            for (var i = 0; i < lattice.Length; i++)
            {
                lattice[i] = random.NextDouble() * 2 - 1;
            }

            for (var x = 0; x < heights.Length; x++)
            {
                var position = x / wavelength;
                var i = (int)position;
                var blend = (1 - Math.Cos((position - i) * Math.PI)) / 2;
                heights[x] += amplitude * (lattice[i] + (lattice[i + 1] - lattice[i]) * blend);
            }

            amplitude /= 2;
            wavelength /= 2;
        }
    }

    /// <summary>A forward then a backward pass; after both, no two neighbours differ by more than the step.</summary>
    private static void LimitSteps(int[] surface, int maxStep)
    {
        if (maxStep == 0)
        {
            return;
        }

        for (var x = 1; x < surface.Length; x++)
        {
            surface[x] = Math.Clamp(value: surface[x], min: surface[x - 1] - maxStep, max: surface[x - 1] + maxStep);
        }

        for (var x = surface.Length - 2; x >= 0; x--)
        {
            surface[x] = Math.Clamp(value: surface[x], min: surface[x + 1] - maxStep, max: surface[x + 1] + maxStep);
        }
    }
}
