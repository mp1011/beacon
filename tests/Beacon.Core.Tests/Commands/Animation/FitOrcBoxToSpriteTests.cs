namespace Beacon.Core.Tests.Commands.Animation;

public class FitOrcBoxToSpriteTests
{
    [Fact]
    public void TheOrcsBoxIsTheIdleFramesHitboxHungFromItsOrigin()
    {
        var orc = new Orc();
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 58, Width: 59, Height: 52),
            Hitbox: new PixelRect(X: 19, Y: 12, Width: 20, Height: 38),
            Origin: new PixelPoint(X: 29, Y: 50)
        );
        orc.Sprite.Sheets = [new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { [EnemyAnimations.Idle] = [[frame]] })];

        new FitOrcBoxToSprite(orc).Execute();

        Assert.Equal(
            expected: (20, 38, new PixelPoint(X: -10, Y: -38)),
            actual: (orc.Width, orc.Height, orc.BoxOffset)
        );
    }

    [Fact]
    public void WithNoSheetTheDefaultBoxStands()
    {
        var orc = new Orc();

        new FitOrcBoxToSprite(orc).Execute();

        Assert.Equal(expected: (20, 38), actual: (orc.Width, orc.Height));
    }
}
