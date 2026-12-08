namespace Beacon.AnimationEditor.Tests.Commands.Navigation;

public class SelectAnimationTests
{
    [Fact]
    public void ShowsTheFirstFrameOfTheChosenAnimation()
    {
        var state = TestSheets.State(EditMode.Region);
        state.FrameIndex = 2;
        state.Drag = new DragState(DragHandle.RegionLeft, TestSheets.Frame, 20, 30, TestSheets.View);

        new SelectAnimation().Execute(state, "idle");

        Assert.Equal("idle", state.AnimationName);
        Assert.Equal(0, state.FrameIndex);
        Assert.Null(state.Drag);
    }
}
