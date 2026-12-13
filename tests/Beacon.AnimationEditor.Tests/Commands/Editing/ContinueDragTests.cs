namespace Beacon.AnimationEditor.Tests.Commands.Editing;

public class ContinueDragTests
{
    private readonly ContinueDrag _continue = new();

    private static EditorState Dragging(EditMode mode, DragHandle handle, int startX, int startY)
    {
        var state = TestSheets.State(mode);
        state.Drag = new DragState(
            handle,
            StartFrame: TestSheets.Frame,
            StartX: startX / 10.0,
            StartY: startY / 10.0,
            TestSheets.View
        );
        return state;
    }

    [Fact]
    public void LeftEdgeGrowsTheRegionAndKeepsHitboxAndOriginOnTheArt()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionLeft, startX: 200, startY: 300);

        _continue.Execute(state, screen: new Point(x: 170, y: 310));

        var frame = state.Frames[0];
        Assert.Equal(expected: new PixelRect(X: 17, Y: 10, Width: 35, Height: 48), actual: frame.Region);
        Assert.Equal(expected: new PixelRect(X: 13, Y: 22, Width: 12, Height: 24), actual: frame.Hitbox);
        Assert.Equal(expected: new PixelPoint(X: 19, Y: 48), actual: frame.Origin);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void TopEdgeGrowsTheRegionAndKeepsHitboxAndOriginOnTheArt()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionTop, startX: 300, startY: 100);

        _continue.Execute(state, screen: new Point(x: 300, y: 80));

        var frame = state.Frames[0];
        Assert.Equal(expected: new PixelRect(X: 20, Y: 8, Width: 32, Height: 50), actual: frame.Region);
        Assert.Equal(expected: new PixelRect(X: 10, Y: 24, Width: 12, Height: 24), actual: frame.Hitbox);
        Assert.Equal(expected: new PixelPoint(X: 16, Y: 50), actual: frame.Origin);
    }

    [Fact]
    public void RightAndBottomEdgesResizeOnly()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionRight, startX: 520, startY: 300);
        _continue.Execute(state, screen: new Point(x: 560, y: 300));
        Assert.Equal(
            expected: TestSheets.Frame with { Region = new PixelRect(X: 20, Y: 10, Width: 36, Height: 48) },
            actual: state.Frames[0]
        );

        state = Dragging(EditMode.Region, DragHandle.RegionBottom, startX: 300, startY: 580);
        _continue.Execute(state, screen: new Point(x: 300, y: 530));
        Assert.Equal(
            expected: TestSheets.Frame with { Region = new PixelRect(X: 20, Y: 10, Width: 32, Height: 43) },
            actual: state.Frames[0]
        );
    }

    [Fact]
    public void MovesRoundToWholePixels()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionRight, startX: 520, startY: 300);

        _continue.Execute(state, screen: new Point(x: 534, y: 300));

        Assert.Equal(expected: 33, actual: state.Frames[0].Region.Width);
    }

    [Fact]
    public void EachMoveIsMeasuredFromWhereTheDragStarted()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionRight, startX: 520, startY: 300);

        _continue.Execute(state, screen: new Point(x: 560, y: 300));
        _continue.Execute(state, screen: new Point(x: 540, y: 300));

        Assert.Equal(expected: 34, actual: state.Frames[0].Region.Width);
    }

    [Fact]
    public void AnEdgeCannotCrossTheOppositeOne()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionLeft, startX: 200, startY: 300);
        _continue.Execute(state, screen: new Point(x: 900, y: 300));
        Assert.Equal(expected: new PixelRect(X: 51, Y: 10, Width: 1, Height: 48), actual: state.Frames[0].Region);

        state = Dragging(EditMode.Region, DragHandle.RegionBottom, startX: 300, startY: 580);
        _continue.Execute(state, screen: new Point(x: 300, y: -500));
        Assert.Equal(expected: new PixelRect(X: 20, Y: 10, Width: 32, Height: 1), actual: state.Frames[0].Region);
    }

    [Fact]
    public void TheRegionStaysInsideTheImage()
    {
        var state = Dragging(EditMode.Region, DragHandle.RegionLeft, startX: 200, startY: 300);
        _continue.Execute(state, screen: new Point(x: -1000, y: 300));
        Assert.Equal(expected: new PixelRect(X: 0, Y: 10, Width: 52, Height: 48), actual: state.Frames[0].Region);

        state = Dragging(EditMode.Region, DragHandle.RegionRight, startX: 520, startY: 300);
        _continue.Execute(state, screen: new Point(x: 5000, y: 300));
        Assert.Equal(expected: new PixelRect(X: 20, Y: 10, Width: 108, Height: 48), actual: state.Frames[0].Region);
    }

    [Fact]
    public void HitboxMoveKeepsItsSize()
    {
        var state = Dragging(EditMode.Hitbox, DragHandle.HitboxMove, startX: 360, startY: 400);

        _continue.Execute(state, screen: new Point(x: 382, y: 381));

        Assert.Equal(
            expected: TestSheets.Frame with { Hitbox = new PixelRect(X: 12, Y: 20, Width: 12, Height: 24) },
            actual: state.Frames[0]
        );
    }

    [Theory]
    [InlineData(DragHandle.HitboxTopLeft, 12, 25, 10, 21)]
    [InlineData(DragHandle.HitboxTopRight, 10, 25, 14, 21)]
    [InlineData(DragHandle.HitboxBottomLeft, 12, 22, 10, 27)]
    [InlineData(DragHandle.HitboxBottomRight, 10, 22, 14, 27)]
    public void HitboxCornerMovesItsTwoEdges(DragHandle corner, int x, int y, int width, int height)
    {
        var state = Dragging(EditMode.Hitbox, handle: corner, startX: 400, startY: 400);

        _continue.Execute(state, screen: new Point(x: 420, y: 430));

        Assert.Equal(
            expected: TestSheets.Frame with { Hitbox = new PixelRect(x, y, width, height) },
            actual: state.Frames[0]
        );
    }

    [Fact]
    public void HitboxCornerCannotCrossTheOppositeOne()
    {
        var state = Dragging(EditMode.Hitbox, DragHandle.HitboxBottomRight, startX: 420, startY: 560);

        _continue.Execute(state, screen: new Point(x: 0, y: 0));

        Assert.Equal(expected: new PixelRect(X: 10, Y: 22, Width: 1, Height: 1), actual: state.Frames[0].Hitbox);
    }

    [Fact]
    public void OriginFollowsTheMouseToTheNearestGridPoint()
    {
        var state = Dragging(EditMode.Origin, DragHandle.Origin, startX: 360, startY: 580);

        _continue.Execute(state, screen: new Point(x: 346, y: 556));

        Assert.Equal(expected: new PixelPoint(X: 15, Y: 46), actual: state.Frames[0].Origin);
    }

    [Fact]
    public void WithoutADragNothingChanges()
    {
        var state = TestSheets.State(EditMode.Region);

        _continue.Execute(state, screen: new Point(x: 10, y: 10));

        Assert.Equal(expected: TestSheets.Frame, actual: state.Frames[0]);
        Assert.False(state.Dirty);
    }

    private static EditorState DraggingSword(DragHandle handle, int startX, int startY)
    {
        var state = TestSheets.State(EditMode.DamageHitbox, TestSheets.SwordFrame);
        state.Drag = new DragState(
            handle,
            StartFrame: TestSheets.SwordFrame,
            StartX: startX / 10.0,
            StartY: startY / 10.0,
            TestSheets.View
        );
        return state;
    }

    [Fact]
    public void MovingTheDamageHitboxLeavesTheHitboxAlone()
    {
        var state = DraggingSword(DragHandle.HitboxMove, startX: 460, startY: 240);

        _continue.Execute(state, screen: new Point(x: 480, y: 230));

        Assert.Equal(
            expected: TestSheets.Frame with { DamageHitbox = new PixelRect(X: 25, Y: 9, Width: 6, Height: 8) },
            actual: state.Frames[0]
        );
        Assert.True(state.Dirty);
    }

    [Fact]
    public void ACornerResizesTheDamageHitbox()
    {
        var state = DraggingSword(DragHandle.HitboxBottomRight, startX: 490, startY: 280);

        _continue.Execute(state, screen: new Point(x: 510, y: 270));

        Assert.Equal(
            expected: TestSheets.Frame with { DamageHitbox = new PixelRect(X: 23, Y: 10, Width: 8, Height: 7) },
            actual: state.Frames[0]
        );
    }

    [Theory]
    [InlineData(300, 200, 360, 250)]
    [InlineData(360, 250, 300, 200)]
    public void DraggingOutANewHitboxMakesTheDamageHitbox(int startX, int startY, int endX, int endY)
    {
        var state = Dragging(EditMode.DamageHitbox, DragHandle.NewHitbox, startX, startY);

        _continue.Execute(state, screen: new Point(endX, endY));

        Assert.Equal(
            expected: TestSheets.Frame with { DamageHitbox = new PixelRect(X: 10, Y: 10, Width: 6, Height: 5) },
            actual: state.Frames[0]
        );
        Assert.True(state.Dirty);
    }

    [Theory]
    [InlineData(300, 200)]
    [InlineData(360, 200)]
    public void AClickOrAFlatDragMakesNoDamageHitbox(int endX, int endY)
    {
        var state = Dragging(EditMode.DamageHitbox, DragHandle.NewHitbox, startX: 300, startY: 200);

        _continue.Execute(state, screen: new Point(endX, endY));

        Assert.Null(state.Frames[0].DamageHitbox);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void MovingTheWeakspotHitboxLeavesTheOtherBoxesAlone()
    {
        var start = TestSheets.WeakFrame with { DamageHitbox = new PixelRect(X: 1, Y: 2, Width: 3, Height: 4) };
        var state = TestSheets.State(EditMode.WeakspotHitbox, start);
        state.Drag = new DragState(
            Handle: DragHandle.HitboxMove,
            StartFrame: start,
            StartX: 46,
            StartY: 24,
            TestSheets.View
        );

        _continue.Execute(state, screen: new Point(x: 480, y: 230));

        Assert.Equal(
            expected: start with { WeakspotHitbox = new PixelRect(X: 25, Y: 9, Width: 6, Height: 8) },
            actual: state.Frames[0]
        );
        Assert.True(state.Dirty);
    }

    [Fact]
    public void DraggingOutANewHitboxInWeakspotModeMakesTheWeakspotHitbox()
    {
        var state = Dragging(EditMode.WeakspotHitbox, DragHandle.NewHitbox, startX: 300, startY: 200);

        _continue.Execute(state, screen: new Point(x: 360, y: 250));

        Assert.Equal(
            expected: TestSheets.Frame with { WeakspotHitbox = new PixelRect(X: 10, Y: 10, Width: 6, Height: 5) },
            actual: state.Frames[0]
        );
    }

    [Theory]
    [InlineData(DragHandle.RegionLeft, 170, 300, 26, 10)]
    [InlineData(DragHandle.RegionTop, 200, 80, 23, 12)]
    public void MovingARegionEdgeKeepsTheWeakspotHitboxOnTheArt(DragHandle edge, int endX, int endY, int x, int y)
    {
        var state = TestSheets.State(EditMode.Region, TestSheets.WeakFrame);
        state.Drag = new DragState(
            Handle: edge,
            StartFrame: TestSheets.WeakFrame,
            StartX: 20.0,
            StartY: edge == DragHandle.RegionTop ? 10.0 : 30.0,
            TestSheets.View
        );

        _continue.Execute(state, screen: new Point(endX, endY));

        Assert.Equal(expected: new PixelRect(x, y, Width: 6, Height: 8), actual: state.Frames[0].WeakspotHitbox);
    }

    [Theory]
    [InlineData(DragHandle.RegionLeft, 170, 300, 26, 10)]
    [InlineData(DragHandle.RegionTop, 200, 80, 23, 12)]
    public void MovingARegionEdgeKeepsTheDamageHitboxOnTheArt(DragHandle edge, int endX, int endY, int x, int y)
    {
        var state = TestSheets.State(EditMode.Region, TestSheets.SwordFrame);
        state.Drag = new DragState(
            Handle: edge,
            StartFrame: TestSheets.SwordFrame,
            StartX: 20.0,
            StartY: edge == DragHandle.RegionTop ? 10.0 : 30.0,
            TestSheets.View
        );

        _continue.Execute(state, screen: new Point(endX, endY));

        Assert.Equal(expected: new PixelRect(x, y, Width: 6, Height: 8), actual: state.Frames[0].DamageHitbox);
    }
}
