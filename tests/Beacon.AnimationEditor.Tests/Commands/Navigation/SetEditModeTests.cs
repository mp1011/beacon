namespace Beacon.AnimationEditor.Tests.Commands.Navigation;

public class SetEditModeTests
{
    [Fact]
    public void ChoosingAModeStopsTheAnimation()
    {
        var state = TestSheets.State();
        state.Animating = true;

        new SetEditMode().Execute(state, EditMode.Hitbox);

        Assert.Equal(EditMode.Hitbox, state.Mode);
        Assert.False(state.Animating);
    }
}
