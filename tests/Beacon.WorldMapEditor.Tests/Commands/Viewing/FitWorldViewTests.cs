namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public class FitWorldViewTests
{
    [Fact]
    public void CentersTheWholeWorldInTheCanvas()
    {
        var view = new WorldView { Fitted = false };

        new FitWorldView().Execute(
            view,
            canvas: new Size(width: 200, height: 200),
            world: TestWorlds.Empty(width: 400, height: 100, topY: -60)
        );

        Assert.Equal(expected: 0.5, actual: view.Scale);
        Assert.Equal(expected: 0, actual: view.ScreenX(0));
        Assert.Equal(expected: 75, actual: view.ScreenY(-60));
        Assert.True(view.Fitted);
    }

    [Fact]
    public void KeepsAUsableScaleInAnEmptyCanvas()
    {
        var view = new WorldView();

        new FitWorldView().Execute(view, canvas: Size.Empty, world: TestWorlds.Empty(width: 400, height: 100));

        Assert.True(view.Scale > 0);
    }
}
