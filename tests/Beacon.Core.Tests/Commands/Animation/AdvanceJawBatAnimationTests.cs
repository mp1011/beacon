namespace Beacon.Core.Tests.Commands.Animation;

public class AdvanceJawBatAnimationTests
{
    [Fact]
    public void SteppingLongEnoughShowsTheNextFrame()
    {
        var jawBat = new JawBat();
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 8, Height: 8),
            Hitbox: new PixelRect(X: 0, Y: 0, Width: 8, Height: 8),
            Origin: new PixelPoint(X: 4, Y: 4)
        );
        jawBat.Sprite.Sheets = [new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { [EnemyAnimations.Flying] = [[frame, frame]] })];
        jawBat.Sprite.Animation = EnemyAnimations.Flying;
        var advance = new AdvanceJawBatAnimation(jawBat);

        for (var step = 0; step <= jawBat.Sprite.FrameDuration; step++)
        {
            advance.Execute();
        }

        Assert.Equal(expected: 1, actual: jawBat.Sprite.Frame);
    }
}
