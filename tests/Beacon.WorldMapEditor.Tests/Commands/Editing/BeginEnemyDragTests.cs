namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class BeginEnemyDragTests
{
    private readonly EditorState _state = new() { Mode = EditorMode.ObjectPlacement };

    public BeginEnemyDragTests()
    {
        _state.Enemies.Add(TestEditing.Enemy(type: "grub", x: 10, y: 10));
        _state.Enemies.Add(TestEditing.Enemy(type: "moth", x: 50, y: 50));
    }

    private void Press(int x, int y) =>
        new BeginEnemyDrag(TestEditing.FindEnemy()).Execute(_state, TestEditing.View(), screen: new Point(x, y));

    [Fact]
    public void SelectsAndGrabsTheEnemyWithoutMarkingTheStateUnsaved()
    {
        Press(x: 52, y: 49);

        Assert.Equal(expected: 1, actual: _state.SelectedEnemy);
        Assert.Equal(
            expected: new EnemyDrag(
                Index: 1,
                Start: new TileCoordinate(X: 50, Y: 50),
                Press: new TileCoordinate(X: 52, Y: 49),
                StartScreen: new Point(x: 52, y: 49)
            ),
            actual: _state.EnemyDrag
        );
        Assert.False(_state.Dirty);
    }

    [Fact]
    public void SelectsNothingOnEmptyMap()
    {
        _state.SelectedEnemy = 1;

        Press(x: 90, y: 90);

        Assert.Equal(expected: -1, actual: _state.SelectedEnemy);
        Assert.Null(_state.EnemyDrag);
    }
}
