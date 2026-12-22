namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class RenderLightLevelsTests
{
    private static readonly TileCoordinate Beacon = new(X: 0, Y: 1);

    private readonly LightMap _lightMap = new();

    /// <summary>
    /// A 40 by 3 world with a solid tile at (2,0), a window at (2,2) and a platform at (4,2), lit by a window around
    /// <see cref="Beacon"/> whose path lengths are set by the test.
    /// </summary>
    private static EditorState State()
    {
        var state = TestEditing.LightState(width: 40, height: 3);
        state.World!.Tiles[2, 0] = 1;
        state.World.Tiles[2, 2] = 2;
        state.World.Tiles[4, 2] = 3;
        return state;
    }

    private LightWindow Lit(params (int X, int Y, float Length)[] tiles)
    {
        var window = LightWindow.Around(Beacon);
        foreach (var (x, y, length) in tiles)
        {
            window.PathLengths[(y - window.Origin.Y) * window.Size + x - window.Origin.X] = length;
        }

        _lightMap.Windows = [window];
        return window;
    }

    private Color Render(EditorState state, int x, int y)
    {
        using var bitmap = TestEditing.RenderLight(_lightMap).Execute(state);
        return bitmap.GetPixel(x, y: y - state.World!.TopY);
    }

    [Fact]
    public void IsOnePixelPerTileOfTheWorld()
    {
        var state = State();
        using var bitmap = TestEditing.RenderLight(_lightMap).Execute(state);

        Assert.Equal(expected: new Size(width: 40, height: 3), actual: bitmap.Size);
    }

    /// <summary>The test bands end at 2, 5, 10, 20 and 30 tiles.</summary>
    [Theory]
    [InlineData(1, 0)]
    [InlineData(3, 1)]
    [InlineData(7, 2)]
    [InlineData(15, 3)]
    [InlineData(25, 4)]
    [InlineData(35, 5)]
    public void ColorsAnOpenTileByItsDarkLevel(int distance, int level)
    {
        var state = State();
        Lit((X: 10, Y: 1, Length: distance));

        Assert.Equal(
            expected: RenderLightLevels.LevelColors[level].ToArgb(),
            actual: Render(state, x: 10, y: 1).ToArgb()
        );
    }

    [Fact]
    public void AnUnlitTileIsTheDarkestLevel()
    {
        _lightMap.Windows = [];

        Assert.Equal(expected: Color.Black.ToArgb(), actual: Render(State(), x: 10, y: 1).ToArgb());
    }

    [Fact]
    public void SolidAndWindowTilesKeepTheirFlatColor()
    {
        var state = State();
        Lit((X: 2, Y: 0, Length: 1), (X: 2, Y: 2, Length: 1));

        Assert.Equal(expected: RenderWorldOverview.ColorOf(1).ToArgb(), actual: Render(state, x: 2, y: 0).ToArgb());
        Assert.Equal(expected: RenderWorldOverview.ColorOf(2).ToArgb(), actual: Render(state, x: 2, y: 2).ToArgb());
    }

    [Fact]
    public void OtherTileTypesAreColoredByTheirDarkLevel()
    {
        var state = State();
        Lit((X: 4, Y: 2, Length: 1));

        Assert.Equal(expected: Color.White.ToArgb(), actual: Render(state, x: 4, y: 2).ToArgb());
    }
}
