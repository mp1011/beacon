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

    [Theory]
    [InlineData(PlayerAnimations.Idle, "hero.pixels.png")]
    [InlineData(PlayerAnimations.Crouch, "hero2.pixels.png")]
    [InlineData(PlayerAnimations.CrouchAttack, "hero2.pixels.png")]
    [InlineData(PlayerAnimations.Turn, "hero2.pixels.png")]
    public void ThePlayersAnimationsComeFromBothSheetsWithTheirImagesEmbedded(string animation, string image)
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

        provider.GetRequiredService<LoadPlayerSprite>().Execute();

        Assert.Equal(image, provider.GetRequiredService<ActorSprite>().SheetOf(animation)?.Image);
        using var stream = provider.GetRequiredService<OpenEmbeddedResource>().Execute(image);
        Assert.True(stream.Length > 0);
    }

    [Fact]
    public void ThePlayersBoxHangsFromTheHerosOriginLikeItsHitbox()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

        provider.GetRequiredService<LoadPlayerSprite>().Execute();

        // Idle hitbox 10,22 under origin 16,46: the box's bottom is on the origin.
        Assert.Equal(new PixelPoint(-6, -24), provider.GetRequiredService<Player>().BoxOffset);
    }
}
