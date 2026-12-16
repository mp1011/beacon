namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>The status line: the tile under the cursor and the zoom.</summary>
public sealed class DescribeCursor(MapScreenToTile mapScreenToTile)
{
    public string Execute(WorldView view, WorldTiles world, Point? screen)
    {
        var tile = screen is { } point && mapScreenToTile.Execute(view, world, screen: point) is { } found
            ? $"{found.X}, {found.Y}"
            : "-";
        return string.Create(
            provider: CultureInfo.InvariantCulture,
            handler: $"Tile {tile} | Zoom {view.Scale:0.##} px/tile"
        );
    }
}
