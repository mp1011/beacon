namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the JawBat sheet embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadJawBatSpriteTests
{
    [Theory]
    [InlineData(EnemyAnimations.Flying)]
    [InlineData(EnemyAnimations.Attack)]
    [InlineData(EnemyAnimations.Hurt)]
    [InlineData(EnemyAnimations.Dead)]
    public void TheJawBatSheetLoadsWithEachAnimationsFrames(string animation)
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var jawBat = provider.GetRequiredService<JawBat>();

        provider.GetRequiredService<LoadJawBatSprite>().Execute();

        Assert.NotEmpty(jawBat.Sprite.FramesOf(animation));
        Assert.Equal(expected: "jaw_bat.pixels.png", actual: jawBat.Sprite.SheetOf(animation)?.Image);
        using var stream = provider.GetRequiredService<OpenEmbeddedResource>().Execute("jaw_bat.pixels.png");
        Assert.True(stream.Length > 0);
    }

    [Fact]
    public void TheJawBatStartsOnFlyingWithABoxFittedToTheSprite()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var jawBat = provider.GetRequiredService<JawBat>();

        provider.GetRequiredService<LoadJawBatSprite>().Execute();

        Assert.Equal(expected: EnemyAnimations.Flying, actual: jawBat.Sprite.Animation);
        var fitted = new JawBat();
        fitted.Sprite.Sheets = jawBat.Sprite.Sheets;
        new FitJawBatBoxToSprite(fitted).Execute();
        Assert.Equal(
            expected: (fitted.Width, fitted.Height, fitted.BoxOffset),
            actual: (jawBat.Width, jawBat.Height, jawBat.BoxOffset)
        );
    }
}
