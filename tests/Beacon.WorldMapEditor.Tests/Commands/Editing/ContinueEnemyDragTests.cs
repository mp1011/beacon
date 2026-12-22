namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class ContinueEnemyDragTests
{
    private readonly EditorState _state = new();
    private readonly WorldView _view = TestEditing.View(scale: 0.25);

    /// <summary>Grabs the second enemy, on tile (200,200), a little right of it at screen (52,50).</summary>
    public ContinueEnemyDragTests()
    {
        _state.Enemies.Add(TestEditing.Enemy(type: "moth", x: 0, y: 0));
        _state.Enemies.Add(TestEditing.Enemy(type: "grub", x: 200, y: 200));
        new BeginEnemyDrag(TestEditing.FindEnemy()).Execute(_state, _view, screen: new Point(x: 52, y: 50));
    }

    private void MoveTo(int x, int y) =>
        new ContinueEnemyDrag().Execute(_state, _view, screen: new Point(x, y));

    [Fact]
    public void MovesOnlyTheGrabbedEnemyByAsMuchAsTheCursorMoved()
    {
        MoveTo(x: 72, y: 40);

        Assert.Equal(
            expected: [TestEditing.Enemy(type: "moth", x: 0, y: 0), TestEditing.Enemy(type: "grub", x: 280, y: 160)],
            actual: _state.Enemies
        );
        Assert.True(_state.Dirty);
    }

    [Fact]
    public void LeavesTheEnemyAloneForAClick()
    {
        MoveTo(x: 52 + ContinueRegionDrag.ClickDistance - 1, y: 50);

        Assert.Equal(expected: TestEditing.Enemy(type: "grub", x: 200, y: 200), actual: _state.Enemies[1]);
        Assert.False(_state.Dirty);
    }

    [Fact]
    public void CanPutTheEnemyBackOnceMoved()
    {
        MoveTo(x: 72, y: 50);
        MoveTo(x: 52, y: 50);

        Assert.Equal(expected: TestEditing.Enemy(type: "grub", x: 200, y: 200), actual: _state.Enemies[1]);
    }

    [Fact]
    public void DoesNothingWithoutADrag()
    {
        _state.EnemyDrag = null;

        MoveTo(x: 72, y: 40);

        Assert.Equal(expected: TestEditing.Enemy(type: "grub", x: 200, y: 200), actual: _state.Enemies[1]);
        Assert.False(_state.Dirty);
    }
}
