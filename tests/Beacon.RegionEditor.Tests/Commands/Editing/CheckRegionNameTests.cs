namespace Beacon.RegionEditor.Tests.Commands.Editing;

public class CheckRegionNameTests
{
    [Theory]
    [InlineData("third", -1, true)]
    [InlineData("first", 0, true)]
    [InlineData("First", -1, true)]
    [InlineData("first", -1, false)]
    [InlineData("first", 1, false)]
    [InlineData("  ", -1, false)]
    public void RejectsBlankAndTakenNames(string name, int index, bool allowed) =>
        Assert.Equal(
            expected: allowed,
            actual: new CheckRegionName().Execute(TestSheets.State().Document, name, index) is null
        );
}
