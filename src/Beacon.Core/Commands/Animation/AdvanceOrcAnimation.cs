namespace Beacon.Core.Commands.Animation;

/// <summary>One fixed step of the orc's animation: its selection, then played the same way as the player's (see <see cref="AdvanceActorAnimation"/>).</summary>
public sealed class AdvanceOrcAnimation(Orc orc, SelectOrcAnimation selectOrcAnimation)
{
    private readonly AdvanceActorAnimation _advance = new(orc.Sprite);

    public void Execute()
    {
        selectOrcAnimation.Execute();
        _advance.Execute();
    }
}
