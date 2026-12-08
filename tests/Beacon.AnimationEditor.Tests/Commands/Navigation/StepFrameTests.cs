namespace Beacon.AnimationEditor.Tests.Commands.Navigation;

public class StepFrameTests
{
    private readonly StepFrame _step = new();

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(2, 1, 0)]
    [InlineData(0, -1, 2)]
    [InlineData(1, -1, 0)]
    public void StepsAndWraps(int from, int delta, int expected)
    {
        var state = TestSheets.State();
        state.FrameIndex = from;

        _step.Execute(state, delta);

        Assert.Equal(expected, state.FrameIndex);
    }

    [Fact]
    public void EndsADragInProgress()
    {
        var state = TestSheets.State(EditMode.Region);
        state.Drag = new DragState(DragHandle.RegionLeft, TestSheets.Frame, 20, 30, TestSheets.View);

        _step.Execute(state, 1);

        Assert.Null(state.Drag);
    }
}
