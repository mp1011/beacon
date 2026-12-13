namespace Beacon.RegionEditor.Tests.Commands.Viewing;

public class DescribeSelectionTests
{
    private readonly DescribeSelection _describe = new();

    [Fact]
    public void GivesTheSelectedRegionsNameAndRectangle() =>
        Assert.Equal(expected: "second: x 30, y 10, 6 x 6", actual: _describe.Execute(TestSheets.State(selected: 1)));

    [Fact]
    public void GivesTheRectangleBeingCreated()
    {
        var state = TestSheets.State();
        state.NewRect = TestSheets.First;

        Assert.Equal(expected: "new region: x 10, y 10, 10 x 8", actual: _describe.Execute(state));
    }

    [Fact]
    public void SaysWhatToDoWithoutASelectionAndMarksUnsavedChanges()
    {
        var state = TestSheets.State();
        state.Dirty = true;

        Assert.Equal(expected: "Drag on empty space to add a region   (unsaved)", actual: _describe.Execute(state));
    }
}
