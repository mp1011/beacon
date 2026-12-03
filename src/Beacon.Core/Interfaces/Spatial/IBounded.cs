namespace Beacon.Core.Interfaces.Spatial;

/// <summary>A positioned object with an axis-aligned width and height in pixels.</summary>
public interface IBounded : IPositioned
{
    int Width { get; }
    int Height { get; }
}
