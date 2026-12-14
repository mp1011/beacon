namespace Beacon.Core.Tests.Integration;

/// <summary>
/// Checks that the hero sprite sheet data Beacon.Web embeds (linked into the test output) is usable. The values in it
/// are free to change, so nothing here depends on them.
/// </summary>
public class ShippedSpriteSheetTests
{
    private static SpriteSheet LoadHero(string name = "hero") =>
        new ParseSpriteSheet().Execute(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, $"{name}.pixels.json")));

    private static IEnumerable<SpriteFrame> EveryFrame() =>
        new[] { LoadHero(), LoadHero("hero2") }.SelectMany(sheet => sheet.Animations.Values).SelectMany(v => v[0]);

    [Fact]
    public void TheTwoSheetsNeverRepeatAnAnimationName() =>
        Assert.Empty(LoadHero("hero2").Animations.Keys.Intersect(LoadHero().Animations.Keys));

    [Theory]
    [InlineData(PlayerAnimations.Idle)]
    [InlineData(PlayerAnimations.Walk)]
    [InlineData(PlayerAnimations.Crouch)]
    [InlineData(PlayerAnimations.CrouchAttack)]
    [InlineData(PlayerAnimations.Turn)]
    public void TheSheetsHaveFramesForEachAnimationThePlayerPlays(string animation) =>
        Assert.NotEmpty(new ActorSprite { Sheets = [LoadHero(), LoadHero("hero2")] }.FramesOf(animation));

    [Fact]
    public void EveryHeroFrameHasAHitboxInsideItsRegion()
    {
        foreach (var frame in EveryFrame())
        {
            Assert.InRange(actual: frame.Hitbox.X, low: 0, high: frame.Region.Width - frame.Hitbox.Width);
            Assert.InRange(actual: frame.Hitbox.Y, low: 0, high: frame.Region.Height - frame.Hitbox.Height);
        }
    }

    [Theory]
    [InlineData(PlayerAnimations.Attack)]
    [InlineData(PlayerAnimations.CrouchAttack)]
    public void AnAttackHasASwordHitboxInsideItsRegion(string animation)
    {
        var frames = new ActorSprite { Sheets = [LoadHero(), LoadHero("hero2")] }.FramesOf(animation);

        var swords = frames.Where(f => f.DamageHitbox is not null).ToList();

        Assert.NotEmpty(swords);
        Assert.All(
            collection: swords,
            action: f =>
            {
                var sword = f.DamageHitbox!.Value;
                Assert.InRange(actual: sword.X, low: 0, high: f.Region.Width - sword.Width);
                Assert.InRange(actual: sword.Y, low: 0, high: f.Region.Height - sword.Height);
            }
        );
    }

    [Fact]
    public void TheBeaconSheetHasAnIdleFrameAndAGlowingLoop()
    {
        var sprite = new ActorSprite { Sheets = [LoadHero("beacon")] };

        Assert.Single(sprite.FramesOf(BeaconAnimations.Idle));
        Assert.True(sprite.FramesOf(BeaconAnimations.Glowing).Count > 1);
    }
}
