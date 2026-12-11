namespace Beacon.AnimationEditor.Tests.Commands.Navigation;

public class ToggleAnimationTests
{
    private readonly ToggleAnimation _toggle = new();

    [Fact]
    public void StartingTurnsEditingOff()
    {
        var state = TestSheets.State(EditMode.Hitbox);
        state.Drag = new DragState(
            DragHandle.HitboxMove,
            StartFrame: TestSheets.Frame,
            StartX: 36,
            StartY: 40,
            TestSheets.View
        );

        _toggle.Execute(state);

        Assert.True(state.Animating);
        Assert.Equal(expected: EditMode.None, actual: state.Mode);
        Assert.Null(state.Drag);
    }

    [Fact]
    public void TogglingAgainStops()
    {
        var state = TestSheets.State();

        _toggle.Execute(state);
        _toggle.Execute(state);

        Assert.False(state.Animating);
    }
}
