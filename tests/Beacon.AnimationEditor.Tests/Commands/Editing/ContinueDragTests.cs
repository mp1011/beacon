namespace Beacon.AnimationEditor.Tests.Commands.Editing;

public class ContinueDragTests
{
    private readonly ContinueDrag _continue = new();

    private static EditorState Dragging(EditMode mode, DragHandle handle, int startX, int startY)
    {
        var state = TestSheets.State(mode);
        state.Drag = new DragState(handle, TestSheets.Frame, startX / 10.0, startY / 10.0, TestSheets.View);
        return state;
    }

    [Fact]
    public void LeftEdgeGrowsTheRegionAndKeepsHitboxAndOriginOnTheArt()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionLeft, 200, 300);

        _continue.Execute(state, new Point(170, 310));

        var frame = state.Frames[0];
        Assert.Equal(new PixelRect(17, 10, 35, 48), frame.Region);
        Assert.Equal(new PixelRect(13, 22, 12, 24), frame.Hitbox);
        Assert.Equal(new PixelPoint(19, 48), frame.Origin);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void TopEdgeGrowsTheRegionAndKeepsHitboxAndOriginOnTheArt()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionTop, 300, 100);

        _continue.Execute(state, new Point(300, 80));

        var frame = state.Frames[0];
        Assert.Equal(new PixelRect(20, 8, 32, 50), frame.Region);
        Assert.Equal(new PixelRect(10, 24, 12, 24), frame.Hitbox);
        Assert.Equal(new PixelPoint(16, 50), frame.Origin);
    }

    [Fact]
    public void RightAndBottomEdgesResizeOnly()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionRight, 520, 300);
        _continue.Execute(state, new Point(560, 300));
        Assert.Equal(TestSheets.Frame with { Region = new PixelRect(20, 10, 36, 48) }, state.Frames[0]);

        state = Dragging(EditMode.Region, DragHandle.RegionBottom, 300, 580);
        _continue.Execute(state, new Point(300, 530));
        Assert.Equal(TestSheets.Frame with { Region = new PixelRect(20, 10, 32, 43) }, state.Frames[0]);
    }

    [Fact]
    public void MovesRoundToWholePixels()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionRight, 520, 300);

        _continue.Execute(state, new Point(534, 300));

        Assert.Equal(33, state.Frames[0].Region.Width);
    }

    [Fact]
    public void EachMoveIsMeasuredFromWhereTheDragStarted()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionRight, 520, 300);

        _continue.Execute(state, new Point(560, 300));
        _continue.Execute(state, new Point(540, 300));

        Assert.Equal(34, state.Frames[0].Region.Width);
    }

    [Fact]
    public void AnEdgeCannotCrossTheOppositeOne()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionLeft, 200, 300);
        _continue.Execute(state, new Point(900, 300));
        Assert.Equal(new PixelRect(51, 10, 1, 48), state.Frames[0].Region);

        state = Dragging(EditMode.Region, DragHandle.RegionBottom, 300, 580);
        _continue.Execute(state, new Point(300, -500));
        Assert.Equal(new PixelRect(20, 10, 32, 1), state.Frames[0].Region);
    }

    [Fact]
    public void TheRegionStaysInsideTheImage()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionLeft, 200, 300);
        _continue.Execute(state, new Point(-1000, 300));
        Assert.Equal(new PixelRect(0, 10, 52, 48), state.Frames[0].Region);

        state = Dragging(EditMode.Region, DragHandle.RegionRight, 520, 300);
        _continue.Execute(state, new Point(5000, 300));
        Assert.Equal(new PixelRect(20, 10, 108, 48), state.Frames[0].Region);
    }

    [Fact]
    public void HitboxMoveKeepsItsSize()
    {
        var state = Dragging(EditMode.Hitbox, DragHandle.HitboxMove, 360, 400);

        _continue.Execute(state, new Point(382, 381));

        Assert.Equal(TestSheets.Frame with { Hitbox = new PixelRect(12, 20, 12, 24) }, state.Frames[0]);
    }

    [Theory]
    [InlineData(DragHandle.HitboxTopLeft, 12, 25, 10, 21)]
    [InlineData(DragHandle.HitboxTopRight, 10, 25, 14, 21)]
    [InlineData(DragHandle.HitboxBottomLeft, 12, 22, 10, 27)]
    [InlineData(DragHandle.HitboxBottomRight, 10, 22, 14, 27)]
    public void HitboxCornerMovesItsTwoEdges(DragHandle corner, int x, int y, int width, int height)
    {
        var state = Dragging(EditMode.Hitbox, corner, 400, 400);

        _continue.Execute(state, new Point(420, 430));

        Assert.Equal(TestSheets.Frame with { Hitbox = new PixelRect(x, y, width, height) }, state.Frames[0]);
    }

    [Fact]
    public void HitboxCornerCannotCrossTheOppositeOne()
    {
        var state = Dragging(EditMode.Hitbox, DragHandle.HitboxBottomRight, 420, 560);

        _continue.Execute(state, new Point(0, 0));

        Assert.Equal(new PixelRect(10, 22, 1, 1), state.Frames[0].Hitbox);
    }

    [Fact]
    public void OriginFollowsTheMouseToTheNearestGridPoint()
    {
        var state = Dragging(EditMode.Origin, DragHandle.Origin, 360, 580);

        _continue.Execute(state, new Point(346, 556));

        Assert.Equal(new PixelPoint(15, 46), state.Frames[0].Origin);
    }

    [Fact]
    public void WithoutADragNothingChanges()
    {
        var state = TestSheets.State(EditMode.Region);

        _continue.Execute(state, new Point(10, 10));

        Assert.Equal(TestSheets.Frame, state.Frames[0]);
        Assert.False(state.Dirty);
    }
}
