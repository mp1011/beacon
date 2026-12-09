namespace Beacon.Core.Commands.Animation;

/// <summary>Picks the orc's animation: Hurt plays through once (see <see cref="HitOrcWithPlayerAttack"/>), then Idle.</summary>
public sealed class SelectOrcAnimation(Orc orc)
{
    public void Execute()
    {
        var sprite = orc.Sprite;
        if (sprite.Animation != OrcAnimations.Hurt || !sprite.Finished)
        {
            return;
        }

        sprite.Animation = OrcAnimations.Idle;
        sprite.Frame = 0;
        sprite.StepsOnFrame = 0;
        sprite.Loops = true;
        sprite.HoldFrame = null;
        sprite.Finished = false;
    }
}
