namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the sprite sheet data embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadPlayerSpriteTests
{
    [Fact]
    public void ThePlayerSpriteGetsTheEmbeddedHerosFourIdleFrames()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var sprite = provider.GetRequiredService<PlayerSprite>();

        provider.GetRequiredService<LoadPlayerSprite>().Execute();

        Assert.Equal(4, sprite.Frames.Count);
        Assert.Equal(768, sprite.Frames[3].Region.X);
    }
}
