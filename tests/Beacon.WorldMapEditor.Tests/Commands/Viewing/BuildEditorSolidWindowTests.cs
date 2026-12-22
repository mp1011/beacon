namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class BuildEditorSolidWindowTests
{
    private static readonly TileCoordinate Origin = new(X: -1, Y: -1);
    private const int Size = 4;

    private static bool[] Build(EditorState state) =>
        new BuildEditorSolidWindow(new FindWorldTileType()).Execute(state, origin: Origin, size: Size);

    private static bool At(bool[] solid, int x, int y) => solid[(y - Origin.Y) * Size + x - Origin.X];

    /// <summary>A 3 by 3 world whose main region covers its top-left 2 by 2 tiles.</summary>
    private static EditorState State()
    {
        var state = TestEditing.LightState(width: 3, height: 3);
        state.Regions[0] = TestEditing.Region(name: "all", x: 0, y: 0, width: 2, height: 2);
        state.World!.Tiles[0, 0] = 1;
        state.World.Tiles[1, 0] = 2;
        state.World.Tiles[1, 1] = 3;
        return state;
    }

    [Fact]
    public void OnlySolidTypedTilesOfARegionBlockLight()
    {
        var solid = Build(State());

        Assert.True(At(solid, x: 0, y: 0));
        Assert.False(At(solid, x: 1, y: 0));
        Assert.False(At(solid, x: 0, y: 1));
        Assert.False(At(solid, x: 1, y: 1));
    }

    [Fact]
    public void TilesOutsideEveryMainRegionAreSolid()
    {
        var state = State();
        state.SecondaryRegions.Add(
            new WorldRegion(
                Name: "s",
                Bounds: new Rectangle(x: 2, y: 0, width: 1, height: 3),
                Layer: new SecondaryLayer()
            )
        );

        var solid = Build(state);

        Assert.True(At(solid, x: 2, y: 0));
        Assert.True(At(solid, x: 0, y: 2));
        Assert.True(At(solid, x: -1, y: -1));
    }

    [Fact]
    public void ARegionsTilesOutsideTheWorldAreEmpty()
    {
        var state = State();
        state.Regions.Add(TestEditing.Region(name: "out", x: -1, y: -1, width: 1, height: 3));

        var solid = Build(state);

        Assert.False(At(solid, x: -1, y: -1));
        Assert.False(At(solid, x: -1, y: 1));
        Assert.True(At(solid, x: 0, y: -1));
    }
}
