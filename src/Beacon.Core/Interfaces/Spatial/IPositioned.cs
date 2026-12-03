namespace Beacon.Core.Interfaces.Spatial;

/// <summary>An object with a 2D position in world pixels.</summary>
public interface IPositioned
{
    float X { get; set; }
    float Y { get; set; }
}
