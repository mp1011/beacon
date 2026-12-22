namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

/// <summary>Over the bands of <see cref="TestEditing.BandsJson"/>: bounds 2, 5, 10, 20 and 30, kill distance 1.</summary>
public class SetDarkBandBoundTests
{
    private readonly DarkLevelBands _bands = TestEditing.Bands();
    private readonly EditorState _state = new();

    private void Set(int level, int distance) => new SetDarkBandBound(_bands).Execute(_state, level, distance);

    [Fact]
    public void SetsOnlyThatBandsBoundAndMarksItUnsaved()
    {
        var expected = _bands.Bands.ToList();
        expected[2] = expected[2] with { UpToDistance = 14 };

        Set(level: 2, distance: 14);

        Assert.Equal(expected, actual: _bands.Bands);
        Assert.True(_state.Dirty);
        Assert.True(_state.DarkBandsEdited);
    }

    [Theory]
    [InlineData(1, 0, 3)]
    [InlineData(1, 50, 9)]
    [InlineData(4, 0, 21)]
    [InlineData(4, 900, 900)]
    public void StopsShortOfTheNeighbouringBounds(int level, int distance, int expected)
    {
        Set(level, distance);

        Assert.Equal(expected, actual: _bands.Bands[level].UpToDistance);
    }

    [Theory]
    [InlineData(1.5f, 2)]
    [InlineData(1f, 2)]
    [InlineData(null, 1)]
    public void KeepsTheFirstBoundPastTheKillDistance(float? killDistance, int expected)
    {
        _bands.KillDistance = killDistance;
        _bands.Bands[0] = _bands.Bands[0] with { UpToDistance = 4 };

        Set(level: 0, distance: 0);

        Assert.Equal(expected, actual: _bands.Bands[0].UpToDistance);
    }

    [Theory]
    [InlineData(2, 10)]
    [InlineData(5, 40)]
    [InlineData(-1, 1)]
    [InlineData(6, 40)]
    public void ChangesNothingForTheSameDistanceOrALevelWithoutABound(int level, int distance)
    {
        var before = _bands.Bands.ToList();

        Set(level, distance);

        Assert.Equal(expected: before, actual: _bands.Bands);
        Assert.False(_state.Dirty);
        Assert.False(_state.DarkBandsEdited);
    }

    [Fact]
    public void ChangesNothingWithoutAWholeTileOfRoom()
    {
        _bands.Bands[1] = _bands.Bands[1] with { UpToDistance = 2.5f };
        _bands.Bands[2] = _bands.Bands[2] with { UpToDistance = 3 };

        Set(level: 1, distance: 3);

        Assert.Equal(expected: 2.5f, actual: _bands.Bands[1].UpToDistance);
        Assert.False(_state.Dirty);
    }
}
