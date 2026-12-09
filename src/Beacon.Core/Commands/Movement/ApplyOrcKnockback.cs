namespace Beacon.Core.Commands.Movement;

/// <summary>Counts down the orc's kickback (see <see cref="HitOrcWithPlayerAttack"/>) and stops it when it has run its course. Run it before the physics.</summary>
public sealed class ApplyOrcKnockback(Orc orc)
{
    public void Execute()
    {
        if (orc.KnockbackStepsLeft <= 0)
        {
            return;
        }

        orc.KnockbackStepsLeft--;
        if (orc.KnockbackStepsLeft == 0)
        {
            orc.Velocity.X = 0;
        }
    }
}
