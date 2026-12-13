namespace Beacon.RegionEditor.Tests.Commands.Editing;

public class AddRegionTests
{
    private readonly AddRegion _add = new(new CheckRegionName());

    [Fact]
    public void AppendsAndSelectsTheRegion()
    {
        var state = TestSheets.State();

        Assert.Null(_add.Execute(state, name: " third ", rect: TestSheets.Second));

        Assert.Equal(
            expected: new NamedRegion(Name: "third", Rect: TestSheets.Second),
            actual: state.Document.Regions[2]
        );
        Assert.Equal(expected: 2, actual: state.SelectedIndex);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void RefusesATakenName()
    {
        var state = TestSheets.State();

        Assert.NotNull(_add.Execute(state, name: "first", rect: TestSheets.Second));

        Assert.Equal(expected: 2, actual: state.Document.Regions.Count);
        Assert.False(state.Dirty);
    }
}
