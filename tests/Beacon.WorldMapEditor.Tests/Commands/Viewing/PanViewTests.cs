namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public class PanViewTests
{
    [Fact]
    public void MovesTheMapWithTheDrag()
    {
        var view = new WorldView { Scale = 4, Left = 10, Top = 20 };

        new PanView().Execute(view, dx: 8, dy: -12);

        Assert.Equal(expected: 8, actual: view.Left);
        Assert.Equal(expected: 23, actual: view.Top);
        Assert.False(view.Fitted);
    }
}
