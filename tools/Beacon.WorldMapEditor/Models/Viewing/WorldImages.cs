namespace Beacon.WorldMapEditor.Models.Viewing;

/// <summary>The pictures the map is drawn from.</summary>
public sealed class WorldImages : IDisposable
{
    /// <summary>The whole world, one flat-colored pixel per tile, rendered once per generation.</summary>
    public Bitmap? Overview { get; set; }

    /// <summary>
    /// The whole world in View Light Levels mode, one pixel per tile: each tile's Dark Level color, or for a solid or
    /// window tile of the Main Layer its flat color. Null until that mode first shows.
    /// </summary>
    public Bitmap? LightLevels { get; set; }

    /// <summary>The <c>tiles</c> sheet, whose art is drawn once zoomed in far enough.</summary>
    public Image? TileSheet { get; set; }

    /// <summary>The pictures of the other tile sets, by name.</summary>
    public Dictionary<string, Image> TileSetImages { get; } = [];

    /// <summary>The picture of a tile set by name, or null if it is not loaded.</summary>
    public Image? TileSetImage(string name) =>
        name == Beacon.Core.Models.Level.TileSheet.DefaultName ? TileSheet : TileSetImages.GetValueOrDefault(name);

    /// <summary>The <c>beacon</c> sheet.</summary>
    public Image? BeaconSheet { get; set; }

    /// <summary>The parts of <see cref="BeaconSheet"/> drawn for each Beacon, back to front.</summary>
    public IReadOnlyList<BeaconArtPart> BeaconParts { get; set; } = [];

    /// <summary>The art of each enemy type that has some, by the type's name.</summary>
    public Dictionary<string, EnemyArt> EnemyArt { get; } = [];

    public void Dispose()
    {
        Overview?.Dispose();
        LightLevels?.Dispose();
        TileSheet?.Dispose();
        foreach (var image in TileSetImages.Values)
        {
            image.Dispose();
        }

        BeaconSheet?.Dispose();
        foreach (var art in EnemyArt.Values)
        {
            art.Sheet.Dispose();
        }
    }
}
