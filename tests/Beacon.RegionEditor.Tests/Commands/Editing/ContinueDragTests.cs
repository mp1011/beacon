namespace Beacon.RegionEditor.Tests.Commands.Editing;

public class ContinueDragTests
{
    // The mouse goes down at sheet (15,14), screen (150,140).
    private static EditorState Dragging(DragHandle handle, double startX = 15, double startY = 14)
    {
        var state = TestSheets.State(selected: 0);
        state.Drag = new DragState(handle, StartRect: TestSheets.First, startX, startY, TestSheets.View);
        return state;
    }

    [Theory]
    [InlineData(DragHandle.Move, 180, 120, 13, 8, 10, 8)]
    [InlineData(DragHandle.Move, -500, 900, 0, 40, 10, 8)]
    [InlineData(DragHandle.Left, 120, 900, 7, 10, 13, 8)]
    [InlineData(DragHandle.Left, 900, 140, 19, 10, 1, 8)]
    [InlineData(DragHandle.Top, 150, 110, 10, 7, 10, 11)]
    [InlineData(DragHandle.Right, 180, 140, 10, 10, 13, 8)]
    [InlineData(DragHandle.Right, 900, 140, 10, 10, 54, 8)]
    [InlineData(DragHandle.Bottom, 150, -100, 10, 10, 10, 1)]
    public void MovesOrResizesWithinTheImage(
        DragHandle handle,
        int screenX,
        int screenY,
        int x,
        int y,
        int width,
        int height)
    {
        var state = Dragging(handle);

        new ContinueDrag().Execute(state, screen: new Point(screenX, screenY));

        Assert.Equal(expected: new PixelRect(x, y, width, height), actual: state.Document.Regions[0].Rect);
        Assert.Equal(expected: "first", actual: state.Document.Regions[0].Name);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void AnUnmovedDragChangesNothing()
    {
        var state = Dragging(DragHandle.Move);

        new ContinueDrag().Execute(state, screen: new Point(x: 152, y: 141));

        Assert.False(state.Dirty);
    }

    [Fact]
    public void ANewRegionIsTheRectangleDraggedOutInsideTheImage()
    {
        var state = Dragging(DragHandle.NewRegion, startX: 40.2, startY: 30.4);

        new ContinueDrag().Execute(state, screen: new Point(x: 900, y: 250));

        Assert.Equal(expected: new PixelRect(X: 40, Y: 25, Width: 24, Height: 5), actual: state.NewRect);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void ANewRegionWithoutAnAreaIsNothing()
    {
        var state = Dragging(DragHandle.NewRegion, startX: 40, startY: 30);

        new ContinueDrag().Execute(state, screen: new Point(x: 401, y: 350));

        Assert.Null(state.NewRect);
    }
}
