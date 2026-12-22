namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class CenterViewOnRegionTests
{
    private static readonly Size Canvas = new(width: 200, height: 100);

    private static EditorState State(EditorMode mode, int selected)
    {
        var state = new EditorState { Mode = mode, SelectedRegion = selected };
        state.Regions.Add(TestEditing.Region(name: "a", x: 0, y: 0));
        state.Regions.Add(TestEditing.Region(name: "b", x: 100, y: -60, width: 30, height: 17));
        return state;
    }

    [Fact]
    public void CentresTheSelectedRegionSoThatAnEnemyAddedNextLandsInIt()
    {
        var state = State(EditorMode.ObjectPlacement, selected: 1);
        var view = new WorldView { Scale = 10 };

        new CenterViewOnRegion().Execute(state, view, Canvas);

        Assert.Equal(expected: 100, actual: view.ScreenX(115));
        Assert.Equal(expected: 50, actual: view.ScreenY(-51.5));
        Assert.Equal(expected: 10, actual: view.Scale);
        Assert.False(view.Fitted);
        Assert.False(state.Dirty);

        new AddWorldEnemy(TestEditing.FindFloor()).Execute(state, view, Canvas, type: "grub");

        var tile = Assert.Single(state.Enemies).Tile;
        Assert.True(state.Regions[1].Bounds.Contains(x: tile.X, y: tile.Y));
    }

    [Theory]
    [InlineData(EditorMode.Regions, 1)]
    [InlineData(EditorMode.Tiles, 1)]
    [InlineData(EditorMode.ObjectPlacement, -1)]
    public void LeavesTheViewInOtherModesAndWithNoRegion(EditorMode mode, int selected)
    {
        var view = new WorldView { Scale = 10, Left = 3, Top = 4 };

        new CenterViewOnRegion().Execute(State(mode, selected), view, Canvas);

        Assert.Equal(expected: (3, 4), actual: (view.Left, view.Top));
        Assert.True(view.Fitted);
    }
}
