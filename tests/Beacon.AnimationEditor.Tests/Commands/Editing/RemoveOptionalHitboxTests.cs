namespace Beacon.AnimationEditor.Tests.Commands.Editing;

public class RemoveOptionalHitboxTests
{
    private readonly RemoveOptionalHitbox _remove = new();

    [Fact]
    public void RemovesTheCurrentFramesDamageHitbox()
    {
        var state = TestSheets.State(EditMode.DamageHitbox, TestSheets.SwordFrame);

        _remove.Execute(state);

        Assert.Equal(expected: TestSheets.Frame, actual: state.Frames[0]);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void RemovesTheCurrentFramesWeakspotHitbox()
    {
        var state = TestSheets.State(EditMode.WeakspotHitbox, TestSheets.WeakFrame);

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
        var state = TestSheets.State(EditMode.DamageHitbox);

        _remove.Execute(state);

        Assert.False(state.Dirty);
    }
}
