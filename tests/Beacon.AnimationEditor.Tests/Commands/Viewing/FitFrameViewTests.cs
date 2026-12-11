namespace Beacon.AnimationEditor.Tests.Commands.Viewing;

public class FitFrameViewTests
{
    private readonly FitFrameView _fit = new();

    [Fact]
    public void UsesTheLargestWholeScaleThatFitsWithAMarginAndCentres()
    {
        // 32 px of margin a side leaves 336x536: the region fits 11x (352 wide is too much), so 10x: 320x480.
        var view = _fit.Execute(
            canvas: new Size(width: 400, height: 600),
            region: new PixelRect(X: 32, Y: 48, Width: 32, Height: 48)
        );

        Assert.Equal(expected: 10, actual: view.Scale);
        Assert.Equal(expected: 40, actual: view.ScreenX(32));
        Assert.Equal(expected: 60, actual: view.ScreenY(48));
    }

    [Fact]
    public void NeverScalesBelowOne() =>
        Assert.Equal(
            expected: 1,
            actual: _fit.Execute(
                canvas: new Size(width: 10, height: 10),
                region: new PixelRect(X: 0, Y: 0, Width: 32, Height: 48)
            ).Scale
        );
}
