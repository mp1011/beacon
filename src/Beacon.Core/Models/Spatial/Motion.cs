namespace Beacon.Core.Models.Spatial;

/// <summary>How a body is moving: its fraction of a pixel and its velocity in subpixels per fixed step.</summary>
public sealed class Motion
{
    public SByteVector Subpixel { get; } = new();
    public IntVector Velocity { get; } = new();
}
