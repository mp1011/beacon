namespace Beacon.Core.Models.Spatial;

/// <summary>A mutable pair of integers. Owners expose it get-only, so only its components can be assigned.</summary>
public sealed class IntVector
{
    public int X { get; set; }
    public int Y { get; set; }
}
