namespace Beacon.RegionEditor.Tests.Commands.Editing;

public class NudgeRegionTests
{
    [Theory]
    [InlineData(1, 0, false, 11, 10, 10, 8)]
    [InlineData(0, -1, false, 10, 9, 10, 8)]
    [InlineData(-100, 100, false, 0, 40, 10, 8)]
    [InlineData(1, 0, true, 10, 10, 11, 8)]
    [InlineData(0, -1, true, 10, 10, 10, 7)]
    [InlineData(-100, 100, true, 10, 10, 1, 38)]
    public void MovesOrResizesTheSelectedRegion(int dx, int dy, bool resize, int x, int y, int width, int height)
    {
        var state = TestSheets.State(selected: 0);

        new NudgeRegion().Execute(state, dx, dy, resize);

        Assert.Equal(expected: new PixelRect(x, y, width, height), actual: state.Document.Regions[0].Rect);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void DoesNothingWithoutASelection()
    {
        var state = TestSheets.State();

        new NudgeRegion().Execute(state, dx: 1, dy: 0, resize: false);

        Assert.False(state.Dirty);
    }
}
