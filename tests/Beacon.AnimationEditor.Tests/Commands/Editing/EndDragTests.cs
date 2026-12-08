namespace Beacon.AnimationEditor.Tests.Commands.Editing;

public class EndDragTests
{
    [Fact]
    public void ClearsTheDragAndKeepsTheEdit()
    {
        var state = TestSheets.State(EditMode.Region);
        var edited = TestSheets.Frame with { Region = new PixelRect(20, 10, 40, 48) };
        state.Frames[0] = edited;
        state.Drag = new DragState(DragHandle.RegionRight, TestSheets.Frame, 52, 30, TestSheets.View);

        new EndDrag().Execute(state);

        Assert.Null(state.Drag);
        Assert.Equal(edited, state.Frames[0]);
    }
}
