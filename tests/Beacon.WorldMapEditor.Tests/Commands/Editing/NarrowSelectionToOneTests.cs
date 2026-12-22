namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class NarrowSelectionToOneTests
{
    private static EditorState State(EditorMode mode) => TestEditing.MainAndSameNamedSecondary(mode);

    [Theory]
    [InlineData(EditorMode.SecondaryRegions, -1, 0)]
    [InlineData(EditorMode.Regions, 1, -1)]
    public void EnteringTilesKeepsTheSelectionOfTheModeJustLeft(EditorMode left, int main, int secondary)
    {
        var state = State(left);
        state.SelectedRegion = 1;
        state.SelectedSecondary = 0;

        new NarrowSelectionToOne().Execute(state);

        Assert.Equal(expected: main, actual: state.SelectedRegion);
        Assert.Equal(expected: secondary, actual: state.SelectedSecondary);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void LeavingObjectPlacementWithNothingSelectedDoesNotBringBackASecondaryRegion()
    {
        var state = State(EditorMode.ObjectPlacement);
        state.SelectedSecondary = 0;

        new NarrowSelectionToOne().Execute(state);

        Assert.Equal(expected: -1, actual: state.SelectedSecondary);
    }
}
