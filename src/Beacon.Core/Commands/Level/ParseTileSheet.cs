namespace Beacon.Core.Commands.Level;

/// <summary>
/// Reads a tile sheet's JSON (an object keyed by letter coordinates, <c>AA</c> top left, <c>AB</c> next right, <c>BA</c>
/// first of row two, each with a <c>type</c> of <c>solid</c>, <c>empty</c>, <c>platform</c>, <c>background</c>, <c>window</c> or <c>water</c>) and adds it to the tile map's sheets under
/// <paramref name="name"/>. Throws <see cref="FormatException"/> for a bad key or type.
/// </summary>
public sealed class ParseTileSheet(TileMap tileMap)
{
    public void Execute(string name, string image, string json)
    {
        using var document = JsonDocument.Parse(json);
        var cells = new List<(int Row, int Column, TileType Type)>();
        foreach (var cell in document.RootElement.EnumerateObject())
        {
            if (cell.Name.Length != 2 || cell.Name.Any(c => c is < 'A' or > 'Z'))
            {
                throw new FormatException($"Tile sheet cell '{cell.Name}' needs two capital letters, like AA.");
            }

            var type = cell.Value.GetProperty("type").GetString();
            cells.Add((
                Row: cell.Name[0] - 'A',
                Column: cell.Name[1] - 'A',
                Type: type switch
                {
                    "solid" => TileType.Solid,
                    "empty" => TileType.Empty,
                    "platform" => TileType.Platform,
                    "background" => TileType.Background,
                    "window" => TileType.Window,
                    "water" => TileType.Water,
                    _ => throw new FormatException($"Tile sheet cell '{cell.Name}' has the unknown type '{type}'."),
                }
            ));
        }

        var columns = cells.Count == 0 ? 1 : cells.Max(cell => cell.Column) + 1;
        tileMap.Sheets[name] = new TileSheet(
            Name: name,
            Image: image,
            Columns: columns,
            Types: cells.ToDictionary(
                keySelector: cell => cell.Row * columns + cell.Column + 1,
                elementSelector: cell => cell.Type
            )
        );
    }
}
