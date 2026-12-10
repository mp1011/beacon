namespace Beacon.Core.Commands.Animation;

/// <summary>Gives the orc the size of its first Idle frame's hitbox, hung from its position as that frame hangs it from its origin. One box for every frame.</summary>
public sealed class FitOrcBoxToSprite(Orc orc)
{
    public void Execute()
    {
        var idle = orc.Sprite.FramesOf(EnemyAnimations.Idle);
        if (idle.Count == 0)
        {
            return;
        }

        var frame = idle[0];
        orc.Width = frame.Hitbox.Width;
        orc.Height = frame.Hitbox.Height;
        orc.BoxOffset = new PixelPoint(frame.Hitbox.X - frame.Origin.X, frame.Hitbox.Y - frame.Origin.Y);
    }
}
