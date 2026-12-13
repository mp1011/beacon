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
        Assert.Equal(
            expected,
            actual: _find.Execute(TestSheets.State(EditMode.Region), TestSheets.View, screen: new Point(x, y))
        );

    [Theory]
    [InlineData(301, 321, DragHandle.HitboxTopLeft)]
    [InlineData(419, 318, DragHandle.HitboxTopRight)]
    [InlineData(297, 559, DragHandle.HitboxBottomLeft)]
    [InlineData(423, 563, DragHandle.HitboxBottomRight)]
    [InlineData(360, 400, DragHandle.HitboxMove)]
    [InlineData(250, 250, DragHandle.None)]
    public void HitboxModeFindsACornerOrTheBody(int x, int y, DragHandle expected) =>
        Assert.Equal(
            expected,
            actual: _find.Execute(TestSheets.State(EditMode.Hitbox), TestSheets.View, screen: new Point(x, y))
        );

    [Fact]
    public void OriginModeTakesAnyPoint() =>
        Assert.Equal(
            expected: DragHandle.Origin,
            actual: _find.Execute(TestSheets.State(EditMode.Origin), TestSheets.View, screen: new Point(x: 5, y: 5))
        );

    [Fact]
    public void NoneModeFindsNothing() =>
        Assert.Equal(
            expected: DragHandle.None,
            actual: _find.Execute(TestSheets.State(EditMode.None), TestSheets.View, screen: new Point(x: 201, y: 300))
        );

    [Fact]
    public void NothingWhileAnimating()
    {
        var state = TestSheets.State(EditMode.Region);
        state.Animating = true;

        Assert.Equal(
            expected: DragHandle.None,
            actual: _find.Execute(state, TestSheets.View, screen: new Point(x: 201, y: 300))
        );
    }

    [Theory]
    [InlineData(431, 201, DragHandle.HitboxTopLeft)]
    [InlineData(489, 281, DragHandle.HitboxBottomRight)]
    [InlineData(460, 240, DragHandle.HitboxMove)]
    [InlineData(360, 400, DragHandle.None)]
    public void DamageHitboxModeFindsTheDamageHitbox(int x, int y, DragHandle expected) =>
        Assert.Equal(
            expected,
            actual: _find.Execute(
                TestSheets.State(EditMode.DamageHitbox, TestSheets.SwordFrame),
                TestSheets.View,
                screen: new Point(x, y)
            )
        );

    [Theory]
    [InlineData(431, 201, DragHandle.HitboxTopLeft)]
    [InlineData(460, 240, DragHandle.HitboxMove)]
    [InlineData(360, 400, DragHandle.None)]
    public void WeakspotHitboxModeFindsTheWeakspotHitbox(int x, int y, DragHandle expected) =>
        Assert.Equal(
            expected,
            actual: _find.Execute(
                TestSheets.State(EditMode.WeakspotHitbox, TestSheets.WeakFrame),
                TestSheets.View,
                screen: new Point(x, y)
            )
        );

    [Fact]
    public void AFrameWithoutAWeakspotHitboxOffersANewOneAnywhere() =>
        Assert.Equal(
            expected: DragHandle.NewHitbox,
            actual: _find.Execute(
                TestSheets.State(EditMode.WeakspotHitbox, TestSheets.SwordFrame),
                TestSheets.View,
                screen: new Point(x: 5, y: 5)
            )
        );

    [Fact]
    public void AFrameWithoutADamageHitboxOffersANewOneAnywhere() =>
        Assert.Equal(
            expected: DragHandle.NewHitbox,
            actual: _find.Execute(
                TestSheets.State(EditMode.DamageHitbox),
                TestSheets.View,
                screen: new Point(x: 5, y: 5)
            )
        );
}
