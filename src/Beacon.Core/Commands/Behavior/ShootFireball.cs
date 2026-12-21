namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// A Scittertooth shoots a fireball: a <see cref="Projectile"/> carrying its damage, speed and sheet, flying the way it
/// faces from the front of its mouth (the open-jaw frame's damage hitbox, else the front of its body), at
/// <see cref="Scittertooth.FireballHeight"/> above its feet. It is added to <see cref="EnemyRoster.Projectiles"/>.
/// </summary>
public sealed class ShootFireball(EnemyRoster roster, PlaceFrameHitbox placeFrameHitbox)
{
    public void Execute(Scittertooth shooter)
    {
        var fireball = new Projectile { Damage = shooter.FireballDamage, FacingLeft = shooter.FacingLeft };
        fireball.Sprite.Sheets = shooter.FireballSheets;
        fireball.Launch(shooter.FireballSpeed);
        fireball.Position.X = MouthX(shooter);
        fireball.Position.Y = shooter.BoxBottom - shooter.FireballHeight;
        roster.Projectiles.Add(fireball);
    }

    private int MouthX(Scittertooth shooter)
    {
        var frames = shooter.Sprite.Frames;
        var mouth = shooter.Sprite.Frame < frames.Count
            ? placeFrameHitbox.Execute(
                body: shooter,
                frames[shooter.Sprite.Frame],
                hitbox: frames[shooter.Sprite.Frame].DamageHitbox,
                mirrored: shooter.FacingLeft
            )
            : null;
        return (mouth, shooter.FacingLeft) switch
        {
            ({ } box, true) => box.X,
            ({ } box, false) => box.X + box.Width,
            (null, true) => shooter.BoxLeft,
            (null, false) => shooter.BoxRight,
        };
    }
}
