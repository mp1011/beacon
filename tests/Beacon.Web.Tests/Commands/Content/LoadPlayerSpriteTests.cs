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

    [Fact]
    public void ThePlayerLoadsEveryHeroSheetWithItsImageEmbedded()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

        provider.GetRequiredService<LoadPlayerSprite>().Execute();

        var images = provider.GetRequiredService<ActorSprite>().Sheets.Select(sheet => sheet.Image).ToList();
        Assert.Equal(
            expected: ["hero.pixels.png", "hero2.pixels.png", "hero-slash.pixels.png", "hero-crouch-slash.pixels.png"],
            actual: images
        );
        var open = provider.GetRequiredService<OpenEmbeddedResource>();
        Assert.All(
            collection: images,
            action: image =>
            {
                using var stream = open.Execute(image);
                Assert.True(stream.Length > 0);
            }
        );
    }

    [Theory]
    [InlineData(PlayerAnimations.Attack, "hero-slash.pixels.png")]
    [InlineData(PlayerAnimations.CrouchAttack, "hero-crouch-slash.pixels.png")]
    public void ThePlayersAttacksAreDrawnFromTheSlashSheets(string animation, string image)
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

        provider.GetRequiredService<LoadPlayerSprite>().Execute();

        var sheet = provider.GetRequiredService<ActorSprite>().SheetOf(animation);
        Assert.Equal(expected: image, actual: sheet?.Image);
    }

    [Fact]
    public void ThePlayersBoxComesFromTheLoadedSprite()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var player = provider.GetRequiredService<Player>();

        provider.GetRequiredService<LoadPlayerSprite>().Execute();

        Assert.Same(expected: player.Sprite, actual: provider.GetRequiredService<ActorSprite>());
        Assert.NotEmpty(player.Sprite.Frames);
    }
}
