namespace Beacon.RegionEditor.Tests.Commands.Editing;

public class SelectRegionTests
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(-1, -1)]
    [InlineData(2, -1)]
    public void SelectsARegionOrNone(int index, int expected)
    {
        var state = TestSheets.State(selected: 0);

        new SelectRegion().Execute(state, index);

        Assert.Equal(expected, actual: state.SelectedIndex);
    }
}
