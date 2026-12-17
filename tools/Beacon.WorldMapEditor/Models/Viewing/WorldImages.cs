namespace Beacon.WorldMapEditor.Models.Viewing;

/// <summary>The pictures the map is drawn from.</summary>
public sealed class WorldImages : IDisposable
{
    /// <summary>The whole world, one flat-colored pixel per tile, rendered once per generation.</summary>
    public Bitmap? Overview { get; set; }

    /// <summary>The <c>tiles</c> sheet, whose art is drawn once zoomed in far enough.</summary>
    public Image? TileSheet { get; set; }

    /// <summary>The <c>beacon</c> sheet.</summary>
    public Image? BeaconSheet { get; set; }

    /// <summary>The part of <see cref="BeaconSheet"/> drawn for each Beacon.</summary>
    public SpriteFrame? BeaconFrame { get; set; }

    public void Dispose()
    {
        Overview?.Dispose();
        TileSheet?.Dispose();
        BeaconSheet?.Dispose();
    }
}
