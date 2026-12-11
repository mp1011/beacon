namespace Beacon.AnimationEditor.Tests.Commands.Navigation;

public class SetEditModeTests
{
    [Fact]
    public void ChoosingAModeStopsTheAnimation()
    {
        var state = TestSheets.State();
        state.Animating = true;

        new SetEditMode().Execute(state, EditMode.Hitbox);

        Assert.Equal(expected: EditMode.Hitbox, actual: state.Mode);
        Assert.False(state.Animating);
    }
}
