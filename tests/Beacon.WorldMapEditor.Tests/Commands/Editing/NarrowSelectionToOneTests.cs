namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class NarrowSelectionToOneTests
{
    private static EditorState State(EditorMode mode)
    {
        var state = new EditorState { Mode = mode };
        state.Regions.Add(TestEditing.Region(name: "a", x: 0, y: 0));
        state.Regions.Add(TestEditing.Region(name: "same", x: 50, y: 0));
        state.SecondaryRegions.Add(
            new WorldRegion(
                Name: "same",
                Bounds: new Rectangle(x: 0, y: 0, width: 5, height: 5),
                Layer: new SecondaryLayer()
            )
        );
        return state;
    }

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
}
