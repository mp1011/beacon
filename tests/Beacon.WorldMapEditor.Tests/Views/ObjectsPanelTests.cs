namespace Beacon.WorldMapEditor.Tests.Views;

public sealed class ObjectsPanelTests
{
    [Fact]
    public void TickingSnapToFloorOnlyTurnsTheSettingOn()
    {
        var state = TestEditing.LightState(width: 5, height: 10);
        var airborne = TestEditing.Enemy(type: "grub", x: 2, y: 2);
        state.Enemies.Add(airborne);
        using var panel = new ObjectsPanel(state, new EnemyTypeRegistry());
        var snap = panel.Controls.OfType<CheckBox>().Single();
        Assert.False(snap.Checked);

        snap.Checked = true;

        Assert.True(state.SnapToFloor);
        Assert.Equal(expected: [airborne], actual: state.Enemies);
        Assert.False(state.Dirty);

        snap.Checked = false;

        Assert.False(state.SnapToFloor);
    }
}
