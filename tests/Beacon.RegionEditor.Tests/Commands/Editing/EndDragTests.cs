namespace Beacon.RegionEditor.Tests.Commands.Editing;

public class EndDragTests
{
    [Fact]
    public void EndsTheDragAndHandsBackTheNewRectangle()
    {
        var state = TestSheets.State();
        state.Drag = new DragState(DragHandle.NewRegion, StartRect: default, StartX: 1, StartY: 1, TestSheets.View);
        state.NewRect = TestSheets.Second;

        Assert.Equal(expected: TestSheets.Second, actual: new EndDrag().Execute(state));

        Assert.Null(state.Drag);
        Assert.Null(state.NewRect);
    }
}
