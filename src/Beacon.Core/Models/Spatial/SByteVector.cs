namespace Beacon.Core.Models.Spatial;

/// <summary>A mutable pair of signed bytes. Owners expose it get-only, so only its components can be assigned.</summary>
public sealed class SByteVector
{
    public sbyte X { get; set; }
    public sbyte Y { get; set; }
}
