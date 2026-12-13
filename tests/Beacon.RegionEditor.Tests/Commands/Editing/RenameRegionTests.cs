namespace Beacon.RegionEditor.Tests.Commands.Editing;

public class RenameRegionTests
{
    private readonly RenameRegion _rename = new(new CheckRegionName());

    [Fact]
    public void RenamesTheSelectedRegionInPlace()
    {
        var state = TestSheets.State(selected: 0);

        Assert.Null(_rename.Execute(state, name: "new"));

        Assert.Equal(expected: new NamedRegion(Name: "new", Rect: TestSheets.First), actual: state.Document.Regions[0]);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void TheSameNameIsNoChange()
    {
        var state = TestSheets.State(selected: 0);

        Assert.Null(_rename.Execute(state, name: "first"));

        Assert.False(state.Dirty);
    }

    [Fact]
    public void RefusesATakenName()
    {
        var state = TestSheets.State(selected: 0);

        Assert.NotNull(_rename.Execute(state, name: "second"));

        Assert.Equal(expected: "first", actual: state.Document.Regions[0].Name);
    }
}
