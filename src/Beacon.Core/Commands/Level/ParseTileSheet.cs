namespace Beacon.Core.Commands.Level;

/// <summary>
/// Reads a tile sheet's JSON (an object keyed by letter coordinates, <c>AA</c> top left, <c>AB</c> next right, <c>BA</c>
/// first of row two, each with a <c>type</c> of <c>solid</c>, <c>empty</c>, <c>platform</c>, <c>background</c>, <c>window</c>, <c>water</c>,
/// <c>slant_floor</c>, <c>slant_ceiling</c> or <c>slant_floor_platform</c>, the slanted ones also with <c>left_y</c> and
/// <c>right_y</c> from 0 (bottom) to 1 (top), and optionally
/// <c>auto_tiles_x</c> and <c>auto_tiles_y</c>, the size of the auto region it is the upper left cell of) and adds it to the
/// tile map's sheets under <paramref name="name"/>. Throws <see cref="FormatException"/> for a bad key, type or slant, but skips an
/// auto region that is not a rectangle of described cells or overlaps an earlier one, as only the editor needs them.
/// </summary>
public sealed class ParseTileSheet(TileMap tileMap)
{
    public void Execute(string name, string image, string json)
    {
        using var document = JsonDocument.Parse(json);
        var slants = new Dictionary<string, Slant>();
        var cells = new List<(int Row, int Column, TileType Type)>();
        foreach (var cell in document.RootElement.EnumerateObject())
        {
            if (cell.Name.Length != 2 || cell.Name.Any(c => c is < 'A' or > 'Z'))
            {
                throw new FormatException($"Tile sheet cell '{cell.Name}' needs two capital letters, like AA.");
            }

            var type = cell.Value.GetProperty("type").GetString();
            var tileType = type switch
            {
                "solid" => TileType.Solid,
                "empty" => TileType.Empty,
                "platform" => TileType.Platform,
                "background" => TileType.Background,
                "window" => TileType.Window,
                "water" => TileType.Water,
                "slant_floor" => TileType.SlantFloor,
                "slant_ceiling" => TileType.SlantCeiling,
                "slant_floor_platform" => TileType.SlantFloorPlatform,
                _ => throw new FormatException($"Tile sheet cell '{cell.Name}' has the unknown type '{type}'."),
            };
            if (tileType.IsSlanted)
            {
                slants[cell.Name] = new Slant(
                    LeftY: ReadHeight(cell, property: "left_y"),
                    RightY: ReadHeight(cell, property: "right_y")
                );
            }

            cells.Add((Row: cell.Name[0] - 'A', Column: cell.Name[1] - 'A', Type: tileType));
        }

        var columns = cells.Count == 0 ? 1 : cells.Max(cell => cell.Column) + 1;
        var ids = cells.ToDictionary(
            keySelector: cell => $"{(char)('A' + cell.Row)}{(char)('A' + cell.Column)}",
            elementSelector: cell => cell.Row * columns + cell.Column + 1
        );
        tileMap.Sheets[name] = new TileSheet(
            Name: name,
            Image: image,
            Columns: columns,
            Types: cells.ToDictionary(
                keySelector: cell => cell.Row * columns + cell.Column + 1,
                elementSelector: cell => cell.Type
            )
        )
        {
            Slants = slants.ToDictionary(keySelector: slant => ids[slant.Key], elementSelector: slant => slant.Value),
            AutoTiles = ReadAutoTiles(document.RootElement, ids, columns),
        };
    }

    /// <summary>The auto region of each tile in one, the regions taken in reading order of their upper left cells.</summary>
    private static Dictionary<int, AutoTileRegion> ReadAutoTiles(JsonElement root, Dictionary<string, int> ids, int columns)
    {
        var known = ids.Values.ToHashSet();
        var tiles = new Dictionary<int, AutoTileRegion>();
        foreach (var cell in root.EnumerateObject().OrderBy(cell => ids[cell.Name]))
        {
            var column = cell.Name[1] - 'A';
            var tilesX = ReadCount(cell.Value, property: "auto_tiles_x");
            var tilesY = ReadCount(cell.Value, property: "auto_tiles_y");
            if (tilesX < 1 || tilesY < 1 || tilesX > columns - column || tilesY > known.Count)
            {
                continue;
            }

            var region = new AutoTileRegion(Column: column, Row: cell.Name[0] - 'A', TilesX: tilesX, TilesY: tilesY);
            var members = Enumerable.Range(start: 0, count: tilesX * tilesY)
                .Select(index => ids[cell.Name] + index / tilesX * columns + index % tilesX)
                .ToList();
            if (members.All(id => known.Contains(id) && !tiles.ContainsKey(id)))
            {
                members.ForEach(id => tiles[id] = region);
            }
        }

        return tiles;
    }

    /// <summary>An edge height of a slanted cell. Throws <see cref="FormatException"/> unless it is a number from 0 to 1.</summary>
    private static double ReadHeight(JsonProperty cell, string property) =>
        cell.Value.TryGetProperty(propertyName: property, value: out var value)
        && value.ValueKind == JsonValueKind.Number
        && value.TryGetDouble(out var height)
        && height is >= 0 and <= 1
            ? height
            : throw new FormatException($"Tile sheet cell '{cell.Name}' is slanted, so it needs a {property} from 0 to 1.");

    /// <summary>A whole number field of a cell; 0 if it is absent or something else.</summary>
    private static int ReadCount(JsonElement cell, string property) =>
        cell.TryGetProperty(propertyName: property, value: out var value)
        && value.ValueKind == JsonValueKind.Number
        && value.TryGetInt32(out var count)
            ? count
            : 0;
}
