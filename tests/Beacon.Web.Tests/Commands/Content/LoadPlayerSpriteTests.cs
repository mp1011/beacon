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
    public void ThePlayerLoadsBothHeroSheetsWithTheirImagesEmbedded()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

        provider.GetRequiredService<LoadPlayerSprite>().Execute();

        var images = provider.GetRequiredService<ActorSprite>().Sheets.Select(sheet => sheet.Image).ToList();
        Assert.Equal(expected: ["hero.pixels.png", "hero2.pixels.png"], actual: images);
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
