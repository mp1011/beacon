namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the orc sheet embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadOrcSpriteTests
{
    [Theory]
    [InlineData(EnemyAnimations.Idle)]
    [InlineData(EnemyAnimations.Walk)]
    [InlineData(EnemyAnimations.Attack)]
    [InlineData(EnemyAnimations.Hurt)]
    public void TheOrcSheetLoadsWithEachAnimationsFrames(string animation)
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var orc = provider.GetRequiredService<Orc>();

        provider.GetRequiredService<LoadOrcSprite>().Execute();

        Assert.NotEmpty(orc.Sprite.FramesOf(animation));
        Assert.Equal("orc.pixels.png", orc.Sprite.SheetOf(animation)?.Image);
        using var stream = provider.GetRequiredService<OpenEmbeddedResource>().Execute("orc.pixels.png");
        Assert.True(stream.Length > 0);
    }

    [Fact]
    public void TheOrcStartsOnIdleWithABoxFittedToTheSprite()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var orc = provider.GetRequiredService<Orc>();

        provider.GetRequiredService<LoadOrcSprite>().Execute();

        Assert.Equal(EnemyAnimations.Idle, orc.Sprite.Animation);
        Assert.Equal((20, 38, new PixelPoint(-10, -38)), (orc.Width, orc.Height, orc.BoxOffset));
    }
}
