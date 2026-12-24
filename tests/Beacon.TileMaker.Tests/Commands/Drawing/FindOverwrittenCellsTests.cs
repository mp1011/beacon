namespace Beacon.TileMaker.Tests.Commands.Drawing;

public sealed class FindOverwrittenCellsTests : IDisposable
{
    private readonly TilesetSheet _sheet = NewSheet();
    private readonly TileCanvas _canvas;

    public FindOverwrittenCellsTests() => _canvas = new TileCanvas(
        image: Pictures.Blank(width: TilesetSheet.CellSize, height: TilesetSheet.CellSize),
        palette: [TileCanvas.Transparent],
        source: new TileSource(_sheet, Cells: new Rectangle(x: 1, y: 0, width: 1, height: 1))
    );

    public void Dispose()
    {
        _canvas.Dispose();
        _sheet.Dispose();
    }

    private static TilesetSheet NewSheet()
    {
        var sheet = new TilesetSheet(name: "rock", tilesX: 2, tilesY: 1);
        Pictures.FillCell(sheet, x: 0, y: 0, Color.Red);
        Pictures.FillCell(sheet, x: 1, y: 0, Color.Red);
        return sheet;
    }

    private IReadOnlyList<Point> Find(TilesetSheet sheet)
    {
        var area = new FindInsertArea();
        return new FindOverwrittenCells(findInsertArea: area, new FindOccupiedCells(area)).Execute(sheet, _canvas);
    }

    [Fact]
    public void PuttingATileBackOverwritesNothing()
    {
        Pictures.SelectCell(_sheet, x: 1, y: 0);
        Assert.Empty(Find(_sheet));
    }

    [Fact]
    public void AnotherOccupiedCellIsOverwritten()
    {
        Pictures.SelectCell(_sheet, x: 0, y: 0);
        Assert.Equal(expected: [new Point(x: 0, y: 0)], actual: Find(_sheet));
    }

    [Fact]
    public void TheSameCellOfAnotherSheetIsOverwritten()
    {
        using var other = NewSheet();
        Pictures.SelectCell(sheet: other, x: 1, y: 0);
        Assert.Equal(expected: [new Point(x: 1, y: 0)], actual: Find(other));
    }
}
