namespace Beacon.Core.Interfaces.Animation;

/// <summary>Something drawn from an animated sprite it owns, which <see cref="AdvanceActorAnimation"/> steps.</summary>
public interface IAnimated
{
    ActorSprite Sprite { get; }
}
