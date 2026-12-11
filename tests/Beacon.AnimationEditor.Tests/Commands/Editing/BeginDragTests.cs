namespace Beacon.AnimationEditor.Tests.Commands.Editing;

public class BeginDragTests
{
    private readonly BeginDrag _begin = new(new FindDragHandle(), new ContinueDrag());

    [Fact]
    public void OffEveryHandleStartsNothing()
    {
        var state = TestSheets.State(EditMode.Region);

        Assert.False(_begin.Execute(state, TestSheets.View, screen: new Point(x: 300, y: 300)));
        Assert.Null(state.Drag);
    }

    [Fact]
    public void OnAnEdgeStartsADragWithoutChangingTheFrame()
    {
        var state = TestSheets.State(EditMode.Region);

        Assert.True(_begin.Execute(state, TestSheets.View, screen: new Point(x: 203, y: 300)));

        Assert.Equal(expected: DragHandle.RegionLeft, actual: state.Drag?.Handle);
        Assert.Equal(expected: TestSheets.View, actual: state.Drag?.View);
        Assert.Equal(expected: TestSheets.Frame, actual: state.Frames[0]);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void OriginModeMovesTheOriginToTheNearestGridPointAtOnce()
    {
        var state = TestSheets.State(EditMode.Origin);

        Assert.True(_begin.Execute(state, TestSheets.View, screen: new Point(x: 364, y: 573)));

        // Sheet (36.4, 57.3) rounds to (36, 57), which is (16, 47) from the region's corner.
        Assert.Equal(expected: new PixelPoint(X: 16, Y: 47), actual: state.Frames[0].Origin);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void EditsOnlyTheCurrentFrame()
    {
        var state = TestSheets.State(EditMode.Origin);
        state.FrameIndex = 1;

        _begin.Execute(state, TestSheets.View, screen: new Point(x: 300, y: 300));

        Assert.Equal(expected: TestSheets.Frame, actual: state.Frames[0]);
        Assert.Equal(expected: new PixelPoint(X: 10, Y: 20), actual: state.Frames[1].Origin);
        Assert.Equal(expected: TestSheets.Frame, actual: state.Frames[2]);
    }
}
