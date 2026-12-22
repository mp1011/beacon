namespace Beacon.Core.Models.Animation;

/// <summary>One of the sprites of an actor built from several (see <see cref="IMultiPart"/>), playing its own animation.</summary>
public sealed class SpritePart(string animation, PixelPoint offset = default) : IAnimated
{
    /// <summary>Where the shown frame's origin goes, relative to the actor's position.</summary>
    public PixelPoint Offset { get; } = offset;

    public ActorSprite Sprite { get; } = new() { Animation = animation };
}
