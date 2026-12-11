namespace Beacon.PixelSnap.Commands.Grid;

/// <summary>Sums, per boundary along one axis, how much the premultiplied RGBA changes across it.</summary>
public sealed class MeasureEdgeProfile
{
    public EdgeProfile Execute(RgbaImage image, ProfileAxis axis)
    {
        var (length, across) = axis == ProfileAxis.X ? (image.Width, image.Height) : (image.Height, image.Width);
        var values = new double[length];
        for (var i = 1; i < length; i++)
        {
            double sum = 0;
            for (var j = 0; j < across; j++)
            {
                var (before, after) = axis == ProfileAxis.X
                    ? (image[i - 1, j], image[i, j])
                    : (image[j, i - 1], image[j, i]);
                sum += Difference(a: before, b: after);
            }

            values[i] = sum;
        }

        var mean = length > 1 ? values.Skip(1).Average() : 0;
        return new EdgeProfile(values, mean);
    }

    /// <summary>Premultiplied, so color hidden under transparent pixels (the generator's noise) adds nothing.</summary>
    private static double Difference(Rgba a, Rgba b) =>
        (Math.Abs(a.R * a.A - b.R * b.A) + Math.Abs(a.G * a.A - b.G * b.A) + Math.Abs(a.B * a.A - b.B * b.A)) / 255.0
        + Math.Abs(a.A - b.A);
}
