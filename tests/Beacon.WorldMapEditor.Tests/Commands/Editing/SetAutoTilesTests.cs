namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class SetAutoTilesTests
{
    [Fact]
    public void SwitchesAutoTilesWithoutModifyingTheDocument()
    {
        var state = new EditorState();
        Assert.False(state.AutoTiles);

        new SetAutoTiles().Execute(state, enabled: true);

        Assert.True(state.AutoTiles);
        Assert.False(state.Dirty);
    }
}
