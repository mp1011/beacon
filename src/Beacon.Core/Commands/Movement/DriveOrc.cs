namespace Beacon.Core.Commands.Movement;

/// <summary>
/// One fixed step of the orc's behavior: idle until the player is within aggro range, then walk toward them (facing them)
/// until the attack distance. No line of sight and no pathfinding: a wall just stops it. Counts down the kickback first (see <see cref="ApplyOrcKnockback"/>) and is not driven while hurt or kicked back. Run it before the physics.
/// A placeholder behavior, likely to be rewritten.
/// </summary>
public sealed class DriveOrc(Orc orc, Player player, ApplyOrcKnockback applyOrcKnockback)
{
    /// <summary>Aggro range, horizontally: 6 tiles between the boxes' centres.</summary>
    public const int AggroRangeX = 6 * TileMap.TileSize;

    /// <summary>Aggro range, vertically: about 2 tiles between the boxes' bottoms.</summary>
    public const int AggroRangeY = 2 * TileMap.TileSize;

    /// <summary>The orc stops walking this close (centre to centre): 1.5 tiles. Attacking is handed over from here.</summary>
    public const int AttackDistance = TileMap.TileSize * 3 / 2;

    /// <summary>Fixed steps the orc idles between the end of one swing and the start of the next.</summary>
    public const int AttackCooldownSteps = 15;

    public void Execute()
    {
        applyOrcKnockback.Execute();

        var sprite = orc.Sprite;
        if (orc.KnockbackStepsLeft > 0 || (sprite.Animation == OrcAnimations.Hurt && !sprite.Finished))
        {
            return;
        }

        if (sprite.Animation == OrcAnimations.Attack)
        {
            // A swing is not interrupted by the player leaving; it ends in a cooldown spent idle.
            if (!sprite.Finished)
            {
                orc.Walk(0);
                return;
            }

            orc.AttackCooldownStepsLeft = AttackCooldownSteps;
            Play(OrcAnimations.Idle);
        }
        else if (orc.AttackCooldownStepsLeft > 0)
        {
            orc.AttackCooldownStepsLeft--;
        }

        var offset = player.BoxCentreX - orc.BoxCentreX;
        var inRange = Math.Abs(offset) <= AggroRangeX && Math.Abs(player.BoxBottom - orc.BoxBottom) <= AggroRangeY;
        var walking = inRange && Math.Abs(offset) > AttackDistance;

        if (inRange && offset != 0)
        {
            orc.FacingLeft = offset < 0;
        }

        orc.Walk(walking ? Math.Sign(offset) : 0);

        if (inRange && !walking && orc.AttackCooldownStepsLeft == 0 && sprite.FramesOf(OrcAnimations.Attack).Count > 0)
        {
            orc.AttackHitRegistered = false;
            Play(OrcAnimations.Attack);
            sprite.Loops = false;
            return;
        }

        Play(walking ? OrcAnimations.Walk : OrcAnimations.Idle);
    }

    private void Play(string animation)
    {
        var sprite = orc.Sprite;
        if (sprite.Animation == animation)
        {
            return;
        }

        sprite.Animation = animation;
        sprite.Frame = 0;
        sprite.StepsOnFrame = 0;
        sprite.Loops = true;
        sprite.HoldFrame = null;
        sprite.Finished = false;
    }
}
