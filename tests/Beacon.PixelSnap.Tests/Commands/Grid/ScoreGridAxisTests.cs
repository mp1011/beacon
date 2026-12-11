namespace Beacon.PixelSnap.Tests.Commands.Grid;

public class ScoreGridAxisTests
{
    private readonly ScoreGridAxis _sut = new();

    /// <summary>Edges every 8 boundaries from 3, with a little everywhere else.</summary>
    private static EdgeProfile Profile()
    {
        var values = new double[200];
        for (var i = 1; i < values.Length; i++)
        {
            values[i] = (i - 3) % 8 == 0 ? 100 : 1;
        }

        return new EdgeProfile(values, Mean: values.Skip(1).Average());
    }

    [Fact]
    public void The_true_grid_beats_its_multiples_fractions_and_shifts()
    {
        var profile = Profile();

        var truth = _sut.Execute(profile, pixelSize: 8, offset: 3);

        Assert.True(truth > _sut.Execute(profile, pixelSize: 16, offset: 3));
        Assert.True(truth > _sut.Execute(profile, pixelSize: 4, offset: 3));
        Assert.True(truth > _sut.Execute(profile, pixelSize: 8, offset: 5));
        Assert.True(truth > _sut.Execute(profile, pixelSize: 8.5, offset: 3));
    }

    [Fact]
    public void A_flat_profile_scores_zero()
    {
        var flat = new EdgeProfile(Values: Enumerable.Repeat(element: 5.0, count: 100).ToArray(), Mean: 5);

        Assert.Equal(expected: 0, actual: _sut.Execute(profile: flat, pixelSize: 8, offset: 0), precision: 6);
    }
}
