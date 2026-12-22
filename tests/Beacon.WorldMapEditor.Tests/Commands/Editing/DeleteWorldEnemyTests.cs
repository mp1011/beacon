namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class DeleteWorldEnemyTests
{
    /// <summary>Two enemies in a selected region.</summary>
    private static EditorState TwoEnemies(int selected)
    {
        var state = new EditorState { Mode = EditorMode.ObjectPlacement, SelectedEnemy = selected, SelectedRegion = 0 };
        state.Regions.Add(TestEditing.Region(name: "a", x: 0, y: 0));
        state.Enemies.Add(TestEditing.Enemy(type: "grub", x: 1, y: 1));
        state.Enemies.Add(TestEditing.Enemy(type: "moth", x: 2, y: 2));
        return state;
    }

    [Fact]
    public void RemovesOnlyTheSelectedEnemy()
    {
        var state = TwoEnemies(selected: 0);

        new DeleteWorldEnemy().Execute(state);

        Assert.Equal(expected: [TestEditing.Enemy(type: "moth", x: 2, y: 2)], actual: state.Enemies);
        Assert.Equal(expected: -1, actual: state.SelectedEnemy);
        Assert.True(state.Dirty);
        Assert.Single(state.Regions);
        Assert.Equal(expected: 0, actual: state.SelectedRegion);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void DoesNothingWithoutASelection(int selected)
    {
        var state = TwoEnemies(selected);

        new DeleteWorldEnemy().Execute(state);

        Assert.Equal(expected: 2, actual: state.Enemies.Count);
        Assert.Single(state.Regions);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void DoesNothingDuringADrag()
    {
        var state = TwoEnemies(selected: 0);
        state.EnemyDrag = new EnemyDrag(
            Index: 0,
            Start: state.Enemies[0].Tile,
            Press: state.Enemies[0].Tile,
            StartScreen: Point.Empty
        );

        new DeleteWorldEnemy().Execute(state);

        Assert.Equal(expected: 2, actual: state.Enemies.Count);
    }
}
