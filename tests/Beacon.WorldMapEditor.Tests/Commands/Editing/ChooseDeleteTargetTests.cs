namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class ChooseDeleteTargetTests
{
    [Theory]
    [InlineData(EditorMode.Regions, DeleteTarget.Region)]
    [InlineData(EditorMode.SecondaryRegions, DeleteTarget.Region)]
    [InlineData(EditorMode.Tiles, DeleteTarget.Region)]
    [InlineData(EditorMode.ViewLightLevels, DeleteTarget.Region)]
    [InlineData(EditorMode.Beacons, DeleteTarget.Beacon)]
    [InlineData(EditorMode.ObjectPlacement, DeleteTarget.Enemy)]
    public void WithNoListFocusedFollowsTheMode(EditorMode mode, DeleteTarget expected)
    {
        var target = new ChooseDeleteTarget().Execute(mode, regionListFocused: false, beaconListFocused: false);

        Assert.Equal(expected, actual: target);
    }

    [Theory]
    [InlineData(EditorMode.Regions)]
    [InlineData(EditorMode.Beacons)]
    [InlineData(EditorMode.ObjectPlacement)]
    public void AFocusedListDeletesWhatItHolds(EditorMode mode)
    {
        var choose = new ChooseDeleteTarget();

        Assert.Equal(
            expected: DeleteTarget.Region,
            actual: choose.Execute(mode, regionListFocused: true, beaconListFocused: false)
        );
        Assert.Equal(
            expected: DeleteTarget.Beacon,
            actual: choose.Execute(mode, regionListFocused: false, beaconListFocused: true)
        );
    }
}
