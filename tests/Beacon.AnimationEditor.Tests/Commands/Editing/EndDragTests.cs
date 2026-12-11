namespace Beacon.AnimationEditor.Tests.Commands.Editing;

public class EndDragTests
{
    [Fact]
    public void ClearsTheDragAndKeepsTheEdit()
    {
        var state = TestSheets.State(EditMode.Region);
        var edited = TestSheets.Frame with { Region = new PixelRect(X: 20, Y: 10, Width: 40, Height: 48) };
        state.Frames[0] = edited;
        state.Drag = new DragState(
            DragHandle.RegionRight,
            StartFrame: TestSheets.Frame,
            StartX: 52,
            StartY: 30,
            TestSheets.View
        );

        new EndDrag().Execute(state);

        Assert.Null(state.Drag);
        Assert.Equal(expected: edited, actual: state.Frames[0]);
    }
}
