namespace Beacon.Core.Commands.Level;

/// <summary>
/// Replaces the tile map's layers with those of a level's layer file, back to front:
/// <c>{"layers": [{"order", "parallaxX", "parallaxY", "originX", "originY", "worldWidth", "worldHeight", "tiles"}]}</c>.
/// <c>tiles</c> is one string per row of space separated cell names of the <c>tiles</c> sheet (<c>AA</c> top left), with
/// <c>..</c> for empty. The sheet must be loaded. Throws <see cref="FormatException"/> for a bad layer.
/// </summary>
public sealed class ParseTileLayers(TileMap tileMap)
{
    private const string EmptyCell = "..";

    public void Execute(string json)
    {
        using var document = JsonDocument.Parse(json);
        var sheet = tileMap.Sheets[TileSheet.DefaultName];
        tileMap.Layers =
        [
            .. document.RootElement.GetProperty("layers")
                .EnumerateArray()
                .Select(layer => ReadLayer(json: layer, sheet))
                .OrderBy(layer => layer.Order),
        ];
    }

    private static TileLayer ReadLayer(JsonElement json, TileSheet sheet)
    {
        var order = json.GetProperty("order").GetInt32();
        if (order == 0)
        {
            throw new FormatException("A tile layer cannot have order 0, which is the Main Layer's.");
        }

        var tiles = ReadTiles(rows: json.GetProperty("tiles"), sheet);
        var worldWidth = json.GetProperty("worldWidth").GetInt32();
        var worldHeight = json.GetProperty("worldHeight").GetInt32();
        if (worldWidth < tiles.GetLength(0) || worldHeight < tiles.GetLength(1))
        {
            throw new FormatException($"The world size of tile layer {order} is smaller than its tiles.");
        }

        return new TileLayer(
            Order: order,
            ParallaxX: json.GetProperty("parallaxX").GetDouble(),
            ParallaxY: json.GetProperty("parallaxY").GetDouble(),
            Origin: new TileCoordinate(
                X: json.GetProperty("originX").GetInt32(),
                Y: json.GetProperty("originY").GetInt32()
            ),
            WorldWidth: worldWidth,
            WorldHeight: worldHeight,
            Tiles: tiles,
            Sheet: sheet.Name
        );
    }

    private static int[,] ReadTiles(JsonElement rows, TileSheet sheet)
    {
        var cells = rows.EnumerateArray()
            .Select(row => row.GetString()!.Split(separator: ' ', options: StringSplitOptions.RemoveEmptyEntries))
            .ToArray();
        if (cells.Length == 0 || cells[0].Length == 0 || cells.Any(row => row.Length != cells[0].Length))
        {
            throw new FormatException("A tile layer needs rows of tiles, all of the same length.");
        }

        var tiles = new int[cells[0].Length, cells.Length];
        for (var y = 0; y < cells.Length; y++)
        {
            for (var x = 0; x < cells[y].Length; x++)
            {
                tiles[x, y] = ReadCell(name: cells[y][x], sheet);
            }
        }

        return tiles;
    }

    private static int ReadCell(string name, TileSheet sheet)
    {
        if (name == EmptyCell)
        {
            return 0;
        }

        if (name.Length == 2 && name[0] is >= 'A' and <= 'Z' && name[1] is >= 'A' and <= 'Z')
        {
            var column = name[1] - 'A';
            var id = (name[0] - 'A') * sheet.Columns + column + 1;
            if (column < sheet.Columns && sheet.Types.ContainsKey(id))
            {
                return id;
            }
        }

        throw new FormatException($"Tile layer cell '{name}' is not on the '{sheet.Name}' sheet.");
    }
}
