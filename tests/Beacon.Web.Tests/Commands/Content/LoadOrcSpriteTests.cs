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
        Assert.Equal(expected: "orc.pixels.png", actual: orc.Sprite.SheetOf(animation)?.Image);
        using var stream = provider.GetRequiredService<OpenEmbeddedResource>().Execute("orc.pixels.png");
        Assert.True(stream.Length > 0);
    }

    [Fact]
    public void TheOrcStartsOnIdleWithABoxFittedToTheSprite()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var orc = provider.GetRequiredService<Orc>();

        provider.GetRequiredService<LoadOrcSprite>().Execute();

        Assert.Equal(expected: EnemyAnimations.Idle, actual: orc.Sprite.Animation);
        Assert.Equal(
            expected: (20, 38, new PixelPoint(X: -10, Y: -38)),
            actual: (orc.Width, orc.Height, orc.BoxOffset)
        );
    }
}
