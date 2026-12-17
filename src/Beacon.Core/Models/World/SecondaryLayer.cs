namespace Beacon.Core.Models.World;

/// <summary>
/// What makes a <see cref="WorldRegion"/> a Secondary Region: the parallax layer it holds. <see cref="Order"/> is
/// negative behind the Main Layer and positive in front of it, and is never 0.
/// </summary>
[ExceedsDependencyLimit("Plain data of a layer, not dependencies.")]
public sealed record SecondaryLayer(
    int Order = -1,
    double ParallaxX = 1,
    double ParallaxY = 1,
    bool RepeatX = false,
    bool RepeatY = false
);
