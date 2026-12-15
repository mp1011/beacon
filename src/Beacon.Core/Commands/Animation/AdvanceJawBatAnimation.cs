namespace Beacon.Core.Commands.Animation;

/// <summary>One fixed step of the JawBat's animation: played the same way as the player's (see <see cref="AdvanceActorAnimation"/>).</summary>
public sealed class AdvanceJawBatAnimation(JawBat jawBat)
{
    private readonly AdvanceActorAnimation _advance = new(jawBat.Sprite);

    public void Execute() => _advance.Execute();
}
