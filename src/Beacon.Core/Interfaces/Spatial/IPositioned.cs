using Beacon.Core.Models.Spatial;

namespace Beacon.Core.Interfaces.Spatial;

/// <summary>An object with a 2D position in whole world pixels, which is where it is drawn and collides.</summary>
public interface IPositioned
{
    IntVector Position { get; }
}
