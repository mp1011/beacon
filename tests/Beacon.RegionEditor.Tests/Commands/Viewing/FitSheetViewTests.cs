namespace Beacon.RegionEditor.Tests.Commands.Viewing;

public class FitSheetViewTests
{
    [Fact]
    public void CentresTheSheetAtTheLargestWholeScale()
    {
        var margin = FitSheetView.Margin;
        var canvas = new Size(width: 100 * 5 + 2 * margin, height: 50 * 7 + 2 * margin);

        Assert.Equal(
            expected: new SheetView(Scale: 5, OriginX: margin, OriginY: margin + 50),
            actual: new FitSheetView().Execute(canvas, image: new Size(width: 100, height: 50))
        );
    }

    [Fact]
    public void NeverScalesBelowOne() =>
        Assert.Equal(
            expected: 1,
            actual: new FitSheetView().Execute(
                canvas: new Size(width: 10, height: 10),
                image: new Size(width: 100, height: 100)
            ).Scale
        );
}
