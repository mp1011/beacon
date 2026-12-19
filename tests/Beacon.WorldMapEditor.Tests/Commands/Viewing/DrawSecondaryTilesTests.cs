namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public class DrawSecondaryTilesTests
{
    private static readonly Color RockArt = Color.FromArgb(alpha: 255, red: 0, green: 250, blue: 0);

    [Fact]
    public void DrawsATileWithTheArtOfItsOwnSet()
    {
        const int scale = DrawWorldView.ArtScale * 2;
        using var rock = new Bitmap(width: 32, height: 16);
        using (var graphics = Graphics.FromImage(rock))
        {
            using var brush = new SolidBrush(RockArt);
            graphics.FillRectangle(brush, x: 16, y: 0, width: 16, height: 16);
        }

        using var images = new WorldImages();
        images.TileSetImages["rock"] = rock;
        var state = TestEditing.SecondaryOnly("sky");
        state.Mode = EditorMode.Tiles;
        state.SecondaryRegions[0] = state.SecondaryRegions[0] with { Layer = new SecondaryLayer(), TileSets = ["rock"] };
        state.TileSetNames.Add("rock");
        state.TileSets["rock"] = new TileSheet(
            Name: "rock",
            Image: "rock.pixels.png",
            Columns: 2,
            Types: new Dictionary<int, TileType> { [1] = TileType.Solid, [2] = TileType.Solid }
        );
        state.SecondaryTiles["sky"] = new() { [new TileCoordinate(X: 10, Y: -50)] = TileId.Pack(slot: 1, cell: 2) };
        using var canvas = new Bitmap(width: 11 * scale, height: scale);
        using var target = Graphics.FromImage(canvas);

        var draw = new DrawSecondaryTiles(
            locateArt: new LocateTileArt(images),
            resolveOpacity: new ResolveLayerOpacity()
        );

        draw.Execute(
            graphics: target,
            canvas: canvas.Size,
            state,
            view: new WorldView { Scale = scale, Left = 10, Top = -50 }
        );

        Assert.Equal(expected: RockArt.ToArgb(), actual: canvas.GetPixel(x: scale / 2, y: scale / 2).ToArgb());
        images.TileSetImages.Clear();
    }
}
