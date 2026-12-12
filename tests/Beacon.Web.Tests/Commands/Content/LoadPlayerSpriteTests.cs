namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the sprite sheet data embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadPlayerSpriteTests
{
    [Fact]
    public void ThePlayerSpriteStartsOnTheEmbeddedHerosIdleFrames()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var sprite = provider.GetRequiredService<ActorSprite>();

        provider.GetRequiredService<LoadPlayerSprite>().Execute();

        Assert.Equal(expected: PlayerAnimations.Idle, actual: sprite.Animation);
        Assert.NotEmpty(sprite.Frames);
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

        Assert.Equal(expected: image, actual: provider.GetRequiredService<ActorSprite>().SheetOf(animation)?.Image);
        using var stream = provider.GetRequiredService<OpenEmbeddedResource>().Execute(image);
        Assert.True(stream.Length > 0);
    }

    [Fact]
    public void ThePlayersBoxIsFittedToTheLoadedSprite()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var player = provider.GetRequiredService<Player>();

        provider.GetRequiredService<LoadPlayerSprite>().Execute();

        var fitted = new Player();
        new FitPlayerBoxToSprite(player: fitted, sprite: provider.GetRequiredService<ActorSprite>()).Execute();
        Assert.Equal(expected: fitted.BoxOffset, actual: player.BoxOffset);
    }
}
