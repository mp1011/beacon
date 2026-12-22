namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Which tiles of a square window of the Main Layer block light, row-major, as the game sees the saved world: a tile
/// outside every main region is solid, and one inside is solid when its type is <see cref="TileType.Solid"/>. A region's
/// tiles outside the generated world are empty, as its file stores them.
/// </summary>
/// <remarks>Like Core's <c>BuildSolidWindow</c>, which reads the game's regions; the editor holds one world grid instead.</remarks>
public sealed class BuildEditorSolidWindow(FindWorldTileType findTileType)
{
    public bool[] Execute(EditorState state, TileCoordinate origin, int size)
    {
        var solid = new bool[size * size];
        Array.Fill(array: solid, value: true);
        var world = state.World;
        var solidByNumber = new Dictionary<int, bool>();
        foreach (var region in state.Regions)
        {
            var bounds = Rectangle.Intersect(
                a: region.Bounds,
                b: new Rectangle(origin.X, origin.Y, width: size, height: size)
            );
            for (var y = bounds.Top; y < bounds.Bottom; y++)
            {
                for (var x = bounds.Left; x < bounds.Right; x++)
                {
                    var inWorld = world is not null && x >= 0 && x < world.Width && y >= world.TopY && y < world.BottomY;
                    var number = inWorld ? world!.At(x, y) : WorldTiles.Empty;
                    if (!solidByNumber.TryGetValue(key: number, value: out var blocks))
                    {
                        blocks = findTileType.Execute(state, number) == TileType.Solid;
                        solidByNumber[number] = blocks;
                    }

                    solid[(y - origin.Y) * size + x - origin.X] = blocks;
                }
            }
        }

        return solid;
    }
}
