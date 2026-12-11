namespace Beacon.AnimationEditor.Tests.Commands.Editing;

public class RemoveSecondaryHitboxTests
{
    private readonly RemoveSecondaryHitbox _remove = new();

    [Fact]
    public void RemovesTheCurrentFramesSecondaryHitbox()
    {
        var state = TestSheets.State(EditMode.SecondaryHitbox, TestSheets.SwordFrame);

        _remove.Execute(state);

        Assert.Equal(expected: TestSheets.Frame, actual: state.Frames[0]);
        Assert.True(state.Dirty);
    }

    [Theory]
    [InlineData(EditMode.Hitbox)]
    [InlineData(EditMode.None)]
    public void DoesNothingOutsideItsEditMode(EditMode mode)
    {
        var state = TestSheets.State(mode, TestSheets.SwordFrame);

        _remove.Execute(state);

        Assert.Equal(expected: TestSheets.SwordFrame, actual: state.Frames[0]);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void AFrameWithoutOneStaysClean()
    {
        var state = TestSheets.State(EditMode.SecondaryHitbox);

        _remove.Execute(state);

        Assert.False(state.Dirty);
    }
}
