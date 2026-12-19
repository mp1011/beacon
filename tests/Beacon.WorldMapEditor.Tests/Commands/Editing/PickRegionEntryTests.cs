namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class PickRegionEntryTests
{
    private static EditorState State(EditorMode mode)
    {
        var state = new EditorState { Mode = mode };
        state.Regions.Add(TestEditing.Region(name: "a", x: 0, y: 0));
        state.Regions.Add(TestEditing.Region(name: "same", x: 50, y: 0));
        state.SecondaryRegions.Add(
            new WorldRegion(
                Name: "same",
                Bounds: new Rectangle(x: 0, y: 0, width: 5, height: 5),
                Layer: new SecondaryLayer()
            )
        );
        return state;
    }

    private static PickRegionEntry Pick() => new(new ListRegionEntries(), keepTile: new KeepSelectedTileListed());

    [Fact]
    public void PickingEachKindSelectsItAndClearsTheOtherWithoutMarkingDirty()
    {
        var state = State(EditorMode.Tiles);

        Pick().Execute(state, row: 2);

        Assert.Equal(expected: 0, actual: state.SelectedSecondary);
        Assert.Equal(expected: -1, actual: state.SelectedRegion);
        Assert.Equal(expected: 2, actual: new ListRegionEntries().Execute(state).Selected);

        Pick().Execute(state, row: 1);

        Assert.Equal(expected: 1, actual: state.SelectedRegion);
        Assert.Equal(expected: -1, actual: state.SelectedSecondary);
        Assert.Equal(expected: 1, actual: new ListRegionEntries().Execute(state).Selected);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void TheDrawTargetIsTheSelectedSecondaryRegionOnlyInTilesMode()
    {
        var state = State(EditorMode.Tiles);

        Assert.Null(state.DrawTarget);

        Pick().Execute(state, row: 2);

        Assert.Equal(expected: "same", actual: state.DrawTarget);

        Pick().Execute(state, row: 0);

        Assert.Null(state.DrawTarget);
    }
}
