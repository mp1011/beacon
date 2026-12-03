namespace Beacon.Core.Interfaces.Spatial;

/// <summary>An object with a 2D position in whole world pixels, which is where it is drawn and collides.</summary>
public interface IPositioned
{
    int X { get; set; }
    int Y { get; set; }
}
