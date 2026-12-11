namespace Beacon.AnimationEditor.Tests.Commands.Navigation;

public class SelectAnimationTests
{
    [Fact]
    public void ShowsTheFirstFrameOfTheChosenAnimation()
    {
        var state = TestSheets.State(EditMode.Region);
        state.FrameIndex = 2;
        state.Drag = new DragState(
            DragHandle.RegionLeft,
            StartFrame: TestSheets.Frame,
            StartX: 20,
            StartY: 30,
            TestSheets.View
        );

        new SelectAnimation().Execute(state, animationName: "idle");

        Assert.Equal(expected: "idle", actual: state.AnimationName);
        Assert.Equal(expected: 0, actual: state.FrameIndex);
        Assert.Null(state.Drag);
    }
}
