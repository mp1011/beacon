namespace Beacon.Core.Commands.Animation;

/// <summary>Gives the JawBat the size of its first Flying frame's hitbox, hung from its position as that frame hangs it from its origin. One box for every frame.</summary>
public sealed class FitJawBatBoxToSprite(JawBat jawBat)
{
    public void Execute()
    {
        var flying = jawBat.Sprite.FramesOf(EnemyAnimations.Flying);
        if (flying.Count == 0)
        {
            return;
        }

        var frame = flying[0];
        jawBat.Width = frame.Hitbox.Width;
        jawBat.Height = frame.Hitbox.Height;
        jawBat.BoxOffset = new PixelPoint(X: frame.Hitbox.X - frame.Origin.X, Y: frame.Hitbox.Y - frame.Origin.Y);
    }
}
