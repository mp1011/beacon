namespace Beacon.Core.Tests.Commands.View;

public class SplitScreenTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public void PutsTheHudAboveTheWorldAtTheSameScale(int scale)
    {
        var split = new SplitScreen().Execute(new ViewPlacement(
            Width: ScreenLayout.Width * scale,
            Height: ScreenLayout.Height * scale,
            OffsetX: 11,
            OffsetY: 7
        ));

        Assert.Equal(
            expected: new PixelRect(
                X: 11,
                Y: 7,
                Width: ScreenLayout.Width * scale,
                Height: ScreenLayout.HudHeight * scale
            ),
            actual: split.Hud
        );
        Assert.Equal(
            expected: new PixelRect(
                X: 11,
                Y: 7 + ScreenLayout.HudHeight * scale,
                Width: Camera.ViewWidth * scale,
                Height: Camera.ViewHeight * scale
            ),
            actual: split.World
        );
    }

    [Fact]
    public void AShrunkScreenIsStillFilledWithoutAGap()
    {
        var split = new SplitScreen().Execute(new ViewPlacement(Width: 213, Height: 119, OffsetX: 0, OffsetY: 0));

        Assert.Equal(expected: split.Hud.Height, actual: split.World.Y);
        Assert.Equal(expected: 119, actual: split.Hud.Height + split.World.Height);
    }
}
