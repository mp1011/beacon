namespace Beacon.RegionEditor.Tests.Commands.Editing;

public class BeginDragTests
{
    private readonly BeginDrag _begin = new(new FindDragHandle(), new SelectRegion(), new ContinueDrag());

    [Fact]
    public void SelectsTheRegionAndStartsDraggingIt()
    {
        var state = TestSheets.State(selected: 0);

        Assert.True(_begin.Execute(state, TestSheets.View, screen: new Point(x: 330, y: 130)));

        Assert.Equal(expected: 1, actual: state.SelectedIndex);
        Assert.Equal(
            expected: new DragState(
                DragHandle.Move,
                StartRect: TestSheets.Second,
                StartX: 33,
                StartY: 13,
                TestSheets.View
            ),
            actual: state.Drag
        );
        Assert.False(state.Dirty);
    }

    [Fact]
    public void EmptySpaceDeselectsAndStartsANewRegion()
    {
        var state = TestSheets.State(selected: 0);

        Assert.True(_begin.Execute(state, TestSheets.View, screen: new Point(x: 500, y: 400)));

        Assert.Equal(expected: -1, actual: state.SelectedIndex);
        Assert.Equal(expected: DragHandle.NewRegion, actual: state.Drag!.Handle);
    }

    [Fact]
    public void OutsideTheSheetStartsNothing()
    {
        var state = TestSheets.State(selected: 0);

        Assert.False(_begin.Execute(state, TestSheets.View, screen: new Point(x: 700, y: 100)));

        Assert.Null(state.Drag);
    }
}
