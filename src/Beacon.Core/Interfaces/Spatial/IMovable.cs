namespace Beacon.Core.Interfaces.Spatial;

/// <summary>A positioned object that moves with a velocity in pixels per second.</summary>
public interface IMovable : IPositioned
{
    float VelocityX { get; set; }
    float VelocityY { get; set; }
}
