namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class AddWorldEnemyTests
{
    [Fact]
    public void AddsAndSelectsAnEnemyOfTheTypeAtTheCentreOfTheViewAndMarksTheStateUnsaved()
    {
        var state = new EditorState();
        state.Enemies.Add(TestEditing.Enemy(type: "grub", x: 1, y: 1));
        var view = new WorldView { Scale = 2, Left = 10, Top = -50, Fitted = false };

        new AddWorldEnemy(TestEditing.FindFloor()).Execute(
            state,
            view,
            canvas: new Size(width: 200, height: 101),
            type: "moth"
        );

        Assert.Equal(
            expected: [TestEditing.Enemy(type: "grub", x: 1, y: 1), TestEditing.Enemy(type: "moth", x: 60, y: -25)],
            actual: state.Enemies
        );
        Assert.Equal(expected: 1, actual: state.SelectedEnemy);
        Assert.True(state.Dirty);
    }

    [Theory]
    [InlineData(true, 7)]
    [InlineData(false, 2)]
    public void PutsTheEnemyOnTheFloorBelowOnlyWhileSnapToFloorIsOn(bool snap, int expectedY)
    {
        var state = TestEditing.LightState(width: 5, height: 10);
        state.World!.Tiles[2, 8] = 1;
        state.SnapToFloor = snap;

        new AddWorldEnemy(TestEditing.FindFloor()).Execute(
            state,
            view: TestEditing.View(),
            canvas: new Size(width: 5, height: 5),
            type: "moth"
        );

        Assert.Equal(expected: [TestEditing.Enemy(type: "moth", x: 2, y: expectedY)], actual: state.Enemies);
    }
}
