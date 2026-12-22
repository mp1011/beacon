namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Draws the whole world into a bitmap, one pixel per tile, for View Light Levels mode: a solid or window tile of the Main
/// Layer in its flat color (see <see cref="RenderWorldOverview.ColorOf"/>), every other tile in the color of its Dark Level
/// (see <see cref="LevelColors"/>) under the <see cref="LightMap"/>.
/// </summary>
public sealed class RenderLightLevels(FindDarkLevel findDarkLevel, FindWorldTileType findTileType)
{
    /// <summary>The color of each Dark Level, 0 (brightest) to 5; a level past the last takes the last.</summary>
    public static readonly IReadOnlyList<Color> LevelColors =
    [
        Color.White,
        Color.FromArgb(alpha: 255, red: 0, green: 200, blue: 0),
        Color.FromArgb(alpha: 255, red: 255, green: 230, blue: 0),
        Color.FromArgb(alpha: 255, red: 255, green: 140, blue: 0),
        Color.FromArgb(alpha: 255, red: 220, green: 0, blue: 0),
        Color.Black,
    ];

    public Bitmap Execute(EditorState state)
    {
        var world = state.World!;
        var drawnByNumber = new Dictionary<int, bool>();
        var pixels = new int[world.Width * world.Height];
        for (var row = 0; row < world.Height; row++)
        {
            for (var x = 0; x < world.Width; x++)
            {
                var number = world.Tiles[x, row];
                if (!drawnByNumber.TryGetValue(key: number, value: out var drawn))
                {
                    drawn = findTileType.Execute(state, number) is TileType.Solid or TileType.Window;
                    drawnByNumber[number] = drawn;
                }

                var color = drawn
                    ? RenderWorldOverview.ColorOf(number)
                    : LevelColor(findDarkLevel.Execute(new TileCoordinate(x, Y: row + world.TopY)).Level);
                pixels[row * world.Width + x] = color.ToArgb();
            }
        }

        var bitmap = new Bitmap(world.Width, world.Height, format: PixelFormat.Format32bppArgb);
        var data = bitmap.LockBits(
            rect: new Rectangle(x: 0, y: 0, world.Width, world.Height),
            flags: ImageLockMode.WriteOnly,
            format: PixelFormat.Format32bppArgb
        );
        // Four bytes a pixel, so rows have no padding.
        Marshal.Copy(source: pixels, startIndex: 0, destination: data.Scan0, length: pixels.Length);
        bitmap.UnlockBits(data);
        return bitmap;
    }

    private static Color LevelColor(int level) =>
        LevelColors[Math.Clamp(
            value: level,
            min: 0,
            max: LevelColors.Count - 1
        )];
}
