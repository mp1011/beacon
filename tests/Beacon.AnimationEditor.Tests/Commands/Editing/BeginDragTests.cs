namespace Beacon.AnimationEditor.Tests.Commands.Editing;

public class BeginDragTests
{
    private readonly BeginDrag _begin = new(new FindDragHandle(), new ContinueDrag());

    [Fact]
    public void OffEveryHandleStartsNothing()
    {
        var state = TestSheets.State(EditMode.Region);

        Assert.False(_begin.Execute(state, TestSheets.View, new Point(300, 300)));
        Assert.Null(state.Drag);
    }

    [Fact]
    public void OnAnEdgeStartsADragWithoutChangingTheFrame()
    {
        var state = TestSheets.State(EditMode.Region);

        Assert.True(_begin.Execute(state, TestSheets.View, new Point(203, 300)));

        Assert.Equal(DragHandle.RegionLeft, state.Drag?.Handle);
        Assert.Equal(TestSheets.View, state.Drag?.View);
        Assert.Equal(TestSheets.Frame, state.Frames[0]);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void OriginModeMovesTheOriginToTheNearestGridPointAtOnce()
    {
        var state = TestSheets.State(EditMode.Origin);

        Assert.True(_begin.Execute(state, TestSheets.View, new Point(364, 573)));

        // Sheet (36.4, 57.3) rounds to (36, 57), which is (16, 47) from the region's corner.
        Assert.Equal(new PixelPoint(16, 47), state.Frames[0].Origin);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void EditsOnlyTheCurrentFrame()
    {
        var state = TestSheets.State(EditMode.Origin);
        state.FrameIndex = 1;

        _begin.Execute(state, TestSheets.View, new Point(300, 300));

        Assert.Equal(TestSheets.Frame, state.Frames[0]);
        Assert.Equal(new PixelPoint(10, 20), state.Frames[1].Origin);
        Assert.Equal(TestSheets.Frame, state.Frames[2]);
    }
}
