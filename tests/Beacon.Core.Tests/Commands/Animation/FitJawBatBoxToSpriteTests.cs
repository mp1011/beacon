namespace Beacon.Core.Tests.Commands.Animation;

public class FitJawBatBoxToSpriteTests
{
    [Fact]
    public void TheJawBatsBoxIsTheFlyingFramesHitboxHungFromItsOrigin()
    {
        var jawBat = new JawBat();
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 40, Height: 32),
            Hitbox: new PixelRect(X: 11, Y: 9, Width: 14, Height: 10),
            Origin: new PixelPoint(X: 20, Y: 15)
        );
        jawBat.Sprite.Sheets = [new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { [EnemyAnimations.Flying] = [[frame]] })];

        new FitJawBatBoxToSprite(jawBat).Execute();

        Assert.Equal(
            expected: (14, 10, new PixelPoint(X: -9, Y: -6)),
            actual: (jawBat.Width, jawBat.Height, jawBat.BoxOffset)
        );
    }

    [Fact]
    public void WithNoSheetTheDefaultBoxStands()
    {
        var jawBat = new JawBat();
        var before = (jawBat.Width, jawBat.Height, jawBat.BoxOffset);

        new FitJawBatBoxToSprite(jawBat).Execute();

        Assert.Equal(expected: before, actual: (jawBat.Width, jawBat.Height, jawBat.BoxOffset));
    }
}
