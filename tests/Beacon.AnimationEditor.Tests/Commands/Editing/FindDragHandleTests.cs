namespace Beacon.AnimationEditor.Tests.Commands.Editing;

public class FindDragHandleTests
{
    private readonly FindDragHandle _find = new();

    [Theory]
    [InlineData(201, 300, DragHandle.RegionLeft)]
    [InlineData(196, 300, DragHandle.RegionLeft)]
    [InlineData(300, 98, DragHandle.RegionTop)]
    [InlineData(518, 300, DragHandle.RegionRight)]
    [InlineData(300, 583, DragHandle.RegionBottom)]
    [InlineData(300, 300, DragHandle.None)]
    [InlineData(201, 700, DragHandle.None)]
    [InlineData(150, 300, DragHandle.None)]
    public void RegionModeFindsTheEdgeNearTheMouse(int x, int y, DragHandle expected) =>
        Assert.Equal(expected, _find.Execute(TestSheets.State(EditMode.Region), TestSheets.View, new Point(x, y)));

    [Theory]
    [InlineData(301, 321, DragHandle.HitboxTopLeft)]
    [InlineData(419, 318, DragHandle.HitboxTopRight)]
    [InlineData(297, 559, DragHandle.HitboxBottomLeft)]
    [InlineData(423, 563, DragHandle.HitboxBottomRight)]
    [InlineData(360, 400, DragHandle.HitboxMove)]
    [InlineData(250, 250, DragHandle.None)]
    public void HitboxModeFindsACornerOrTheBody(int x, int y, DragHandle expected) =>
        Assert.Equal(expected, _find.Execute(TestSheets.State(EditMode.Hitbox), TestSheets.View, new Point(x, y)));

    [Fact]
    public void OriginModeTakesAnyPoint() =>
        Assert.Equal(DragHandle.Origin, _find.Execute(TestSheets.State(EditMode.Origin), TestSheets.View, new Point(5, 5)));

    [Fact]
    public void NoneModeFindsNothing() =>
        Assert.Equal(DragHandle.None, _find.Execute(TestSheets.State(EditMode.None), TestSheets.View, new Point(201, 300)));

    [Fact]
    public void NothingWhileAnimating()
    {
        var state = TestSheets.State(EditMode.Region);
        state.Animating = true;

        Assert.Equal(DragHandle.None, _find.Execute(state, TestSheets.View, new Point(201, 300)));
    }

    [Theory]
    [InlineData(431, 201, DragHandle.HitboxTopLeft)]
    [InlineData(489, 281, DragHandle.HitboxBottomRight)]
    [InlineData(460, 240, DragHandle.HitboxMove)]
    [InlineData(360, 400, DragHandle.None)]
    public void SecondaryHitboxModeFindsTheSecondaryHitbox(int x, int y, DragHandle expected) =>
        Assert.Equal(expected, _find.Execute(TestSheets.State(EditMode.SecondaryHitbox, TestSheets.SwordFrame), TestSheets.View, new Point(x, y)));

    [Fact]
    public void AFrameWithoutASecondaryHitboxOffersANewOneAnywhere() =>
        Assert.Equal(DragHandle.NewHitbox, _find.Execute(TestSheets.State(EditMode.SecondaryHitbox), TestSheets.View, new Point(5, 5)));
}
