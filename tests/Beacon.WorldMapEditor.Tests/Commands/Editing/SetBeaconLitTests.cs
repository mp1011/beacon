namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class SetBeaconLitTests
{
    private static EditorState TwoBeacons()
    {
        var state = new EditorState();
        state.Beacons.Add(new TileCoordinate(X: 1, Y: 1));
        state.Beacons.Add(new TileCoordinate(X: 2, Y: 2));
        return state;
    }

    [Fact]
    public void ChecksABeaconWithoutMarkingTheDocumentUnsaved()
    {
        var state = TwoBeacons();

        new SetBeaconLit().Execute(state, index: 1, lit: true);

        Assert.Equal(expected: [new TileCoordinate(X: 2, Y: 2)], actual: state.LitBeacons);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void UnchecksABeacon()
    {
        var state = TwoBeacons();
        state.LitBeacons.Add(new TileCoordinate(X: 1, Y: 1));
        state.LitBeacons.Add(new TileCoordinate(X: 2, Y: 2));

        new SetBeaconLit().Execute(state, index: 0, lit: false);

        Assert.Equal(expected: [new TileCoordinate(X: 2, Y: 2)], actual: state.LitBeacons);
        Assert.False(state.Dirty);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void IgnoresAnIndexOutOfRange(int index)
    {
        var state = TwoBeacons();

        new SetBeaconLit().Execute(state, index, lit: true);

        Assert.Empty(state.LitBeacons);
    }
}
