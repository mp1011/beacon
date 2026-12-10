namespace Beacon.Core.Tests.Commands.Animation;

public class FitOrcBoxToSpriteTests
{
    [Fact]
    public void TheOrcsBoxIsTheIdleFramesHitboxHungFromItsOrigin()
    {
        var orc = new Orc();
        var frame = new SpriteFrame(new PixelRect(0, 58, 59, 52), new PixelRect(19, 12, 20, 38), new PixelPoint(29, 50));
        orc.Sprite.Sheets = [new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { [EnemyAnimations.Idle] = [[frame]] })];

        new FitOrcBoxToSprite(orc).Execute();

        Assert.Equal((20, 38, new PixelPoint(-10, -38)), (orc.Width, orc.Height, orc.BoxOffset));
    }

    [Fact]
    public void WithNoSheetTheDefaultBoxStands()
    {
        var orc = new Orc();

        new FitOrcBoxToSprite(orc).Execute();

        Assert.Equal((20, 38), (orc.Width, orc.Height));
    }
}
