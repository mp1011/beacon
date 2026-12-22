namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class EndEnemyDragTests
{
    private const int FloorY = 38;
    private readonly EditorState _state = TestEditing.LightState(width: 40, height: 40);
    private readonly WorldView _view = TestEditing.View();

    /// <summary>Grabs an enemy in the air on tile (5,5) of a world whose row under <see cref="FloorY"/> is solid.</summary>
    public EndEnemyDragTests()
    {
        for (var x = 0; x < 40; x++)
        {
            _state.World!.Tiles[x, FloorY + 1] = 1;
        }

        _state.Enemies.Add(TestEditing.Enemy(type: "grub", x: 5, y: 5));
        new BeginEnemyDrag(TestEditing.FindEnemy()).Execute(_state, _view, screen: new Point(x: 5, y: 5));
        Assert.NotNull(_state.EnemyDrag);
    }

    private void DragTo(int x, int y) => new ContinueEnemyDrag().Execute(_state, _view, screen: new Point(x, y));

    private void Release() => new EndEnemyDrag(TestEditing.FindFloor()).Execute(_state);

    private void AssertEnemyAt(int x, int y) =>
        Assert.Equal(expected: [TestEditing.Enemy(type: "grub", x, y)], actual: _state.Enemies);

    [Fact]
    public void DropsTheEnemyToTheFloorOnlyOnRelease()
    {
        _state.SnapToFloor = true;

        DragTo(x: 25, y: 12);
        AssertEnemyAt(x: 25, y: 12);

        Release();
        AssertEnemyAt(x: 25, y: FloorY);
        Assert.Null(_state.EnemyDrag);
    }

    [Fact]
    public void LeavesTheEnemyWhereItWasDroppedWithTheSettingOff()
    {
        DragTo(x: 25, y: 12);
        Release();

        AssertEnemyAt(x: 25, y: 12);
        Assert.Null(_state.EnemyDrag);
    }

    [Fact]
    public void LeavesAnEnemyDroppedOutsideEveryRegionWhereItIs()
    {
        _state.SnapToFloor = true;

        DragTo(x: 60, y: 12);
        Release();

        AssertEnemyAt(x: 60, y: 12);
    }

    [Fact]
    public void AClickLeavesAnEnemyInTheAirAndTheDocumentSaved()
    {
        _state.SnapToFloor = true;

        Release();

        AssertEnemyAt(x: 5, y: 5);
        Assert.Null(_state.EnemyDrag);
        Assert.False(_state.Dirty);
    }

    [Fact]
    public void DoesNothingWithoutADrag()
    {
        _state.SnapToFloor = true;
        _state.EnemyDrag = null;

        Release();

        AssertEnemyAt(x: 5, y: 5);
        Assert.False(_state.Dirty);
    }
}
