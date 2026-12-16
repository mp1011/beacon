namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class BeginRegionDragTests : IDisposable
{
    private readonly WorldImages _images = new();

    public void Dispose() => _images.Dispose();

    private EditorState State() => TestEditing.Regions(_images, TestEditing.Region(name: "a", x: 10, y: 10));

    private static bool Begin(EditorState state, int x, int y) =>
        TestEditing.BeginDrag().Execute(state, TestEditing.View(), screen: new Point(x, y));

    [Fact]
    public void SelectsTheRegionPressedWithoutChangingIt()
    {
        var state = State();

        Assert.True(Begin(state, x: 20, y: 20));

        Assert.Equal(expected: 0, actual: state.SelectedRegion);
        Assert.Equal(expected: RegionDragHandle.Move, actual: state.Drag!.Handle);
        Assert.Equal(expected: state.Regions[0].Bounds, actual: state.Drag.Start);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void DeselectsWhenPressingEmptyWorld()
    {
        var state = State();
        state.SelectedRegion = 0;

        Assert.True(Begin(state, x: 100, y: 30));

        Assert.Equal(expected: -1, actual: state.SelectedRegion);
        Assert.Equal(expected: RegionDragHandle.NewRegion, actual: state.Drag!.Handle);
        Assert.Null(state.Ghost);
    }

    [Fact]
    public void StartsNothingOffTheWorld()
    {
        var state = State();

        Assert.False(Begin(state, x: 500, y: 30));
        Assert.Null(state.Drag);
    }
}
