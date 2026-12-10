namespace Beacon.Core.Commands.Animation;

/// <summary>One fixed step of the orc's animation: played the same way as the player's (see <see cref="AdvanceActorAnimation"/>). Its behavior states choose what plays.</summary>
public sealed class AdvanceOrcAnimation(Orc orc)
{
    private readonly AdvanceActorAnimation _advance = new(orc.Sprite);

    public void Execute() => _advance.Execute();
}
