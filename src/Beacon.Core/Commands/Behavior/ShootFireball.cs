namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// A Scittertooth shoots a fireball: a <see cref="Projectile"/> carrying its damage, speed and sheet, flying the way it
/// faces from the front of its open jaws, <see cref="Scittertooth.FireballRise"/> above their middle (the shown frame's damage hitbox, else its body). It is added
/// to <see cref="EnemyRoster.Projectiles"/>.
/// </summary>
public sealed class ShootFireball(EnemyRoster roster, PlaceFrameHitbox placeFrameHitbox)
{
    public void Execute(Scittertooth shooter)
    {
        var jaws = Jaws(shooter);
        var fireball = new Projectile { Damage = shooter.FireballDamage, FacingLeft = shooter.FacingLeft };
        fireball.Sprite.Sheets = shooter.FireballSheets;
        fireball.Launch(shooter.FireballSpeed);
        fireball.Position.X = shooter.FacingLeft ? jaws.X : jaws.X + jaws.Width;
        fireball.Position.Y = jaws.Y + jaws.Height / 2 - shooter.FireballRise;
        roster.Projectiles.Add(fireball);
    }

    private PixelRect Jaws(Scittertooth shooter)
    {
        var body = new PixelRect(X: shooter.BoxLeft, Y: shooter.BoxTop, shooter.Width, shooter.Height);
        var frames = shooter.Sprite.Frames;
        if (shooter.Sprite.Frame >= frames.Count)
        {
            return body;
        }

        var frame = frames[shooter.Sprite.Frame];
        return placeFrameHitbox.Execute(
            body: shooter,
            frame,
            hitbox: frame.DamageHitbox,
            mirrored: shooter.FacingLeft
        ) ?? body;
    }
}
