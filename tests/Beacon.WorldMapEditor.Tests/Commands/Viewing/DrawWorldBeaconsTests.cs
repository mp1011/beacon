namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class DrawWorldBeaconsTests
{
    /// <summary>One Beacon on tile (50,50) on a plain blue canvas, one pixel a tile.</summary>
    private static Bitmap Draw(EditorMode mode)
    {
        var bands = new DarkLevelBands();
        new ParseDarkLevelBands(bands).Execute(TestEditing.BandsJson());
        var state = new EditorState { Mode = mode };
        state.Beacons.Add(new TileCoordinate(X: 50, Y: 50));
        var canvas = new Bitmap(width: 100, height: 100);
        using var graphics = Graphics.FromImage(canvas);
        graphics.Clear(Color.Blue);
        new DrawWorldBeacons(bands).Execute(graphics, state, TestEditing.View());
        return canvas;
    }

    [Fact]
    public void MarksTheBeaconAndCirclesItWhereTheLastDarkLevelStarts()
    {
        using var canvas = Draw(EditorMode.Beacons);

        var reach = DrawWorldBeacons.ReachColor.ToArgb();
        Assert.Equal(expected: reach, actual: canvas.GetPixel(x: 80, y: 50).ToArgb());
        Assert.Equal(expected: reach, actual: canvas.GetPixel(x: 50, y: 20).ToArgb());
        Assert.Equal(expected: Color.Blue.ToArgb(), actual: canvas.GetPixel(x: 70, y: 50).ToArgb());
        Assert.NotEqual(expected: Color.Blue.ToArgb(), actual: canvas.GetPixel(x: 50, y: 50).ToArgb());
    }

    [Theory]
    [InlineData(EditorMode.Regions)]
    [InlineData(EditorMode.Tiles)]
    public void DrawsNothingInOtherModes(EditorMode mode)
    {
        using var canvas = Draw(mode);

        Assert.Equal(expected: Color.Blue.ToArgb(), actual: canvas.GetPixel(x: 80, y: 50).ToArgb());
        Assert.Equal(expected: Color.Blue.ToArgb(), actual: canvas.GetPixel(x: 50, y: 50).ToArgb());
    }
}
