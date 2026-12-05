namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the sprite sheet data embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadPlayerSpriteTests
{
    [Fact]
    public void ThePlayerSpriteGetsTheEmbeddedHerosFourIdleFrames()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var sprite = provider.GetRequiredService<ActorSprite>();

        provider.GetRequiredService<LoadPlayerSprite>().Execute();

        Assert.Equal(PlayerAnimations.Idle, sprite.Animation);
        Assert.Equal(4, sprite.Frames.Count);
        Assert.Equal(new PixelRect(96, 0, 32, 48), sprite.Frames[3].Region);
    }

    [Fact]
    public void ThePlayersBoxHangsFromTheHerosOriginLikeItsHitbox()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

        provider.GetRequiredService<LoadPlayerSprite>().Execute();

        // Idle hitbox 10,22 under origin 16,48: the box's bottom is 2 px above the origin.
        Assert.Equal(new PixelPoint(-6, -26), provider.GetRequiredService<Player>().BoxOffset);
    }
}
