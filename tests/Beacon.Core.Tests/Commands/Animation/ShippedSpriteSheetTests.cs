namespace Beacon.Core.Tests.Commands.Animation;

/// <summary>Checks the hero sprite sheet data that Beacon.Web embeds (linked into the test output).</summary>
public class ShippedSpriteSheetTests
{
    private const int CellWidth = 32;
    private const int CellHeight = 48;

    private static SpriteSheet LoadHero(string name = "hero") =>
        new ParseSpriteSheet().Execute(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, $"{name}.pixels.json")));

    private static IEnumerable<SpriteFrame> EveryFrame() =>
        new[] { LoadHero(), LoadHero("hero2") }.SelectMany(sheet => sheet.Animations.Values).SelectMany(v => v[0]);

    [Fact]
    public void TheSecondSheetAddsFourFrameCrouchAndTurnAnimationsWithoutRepeatingAName()
    {
        var second = LoadHero("hero2").Animations;

        Assert.All(
            collection: [PlayerAnimations.Crouch, PlayerAnimations.CrouchAttack, PlayerAnimations.Turn],
            action: name => Assert.Equal(expected: 4, actual: second[name][0].Count)
        );
        Assert.Empty(second.Keys.Intersect(LoadHero().Animations.Keys));
    }

    [Fact]
    public void TheHeroIdlesOnFourFramesAlongTheSheetsFirstRow()
    {
        var idle = LoadHero().Animations[PlayerAnimations.Idle][0];

        Assert.Equal(
            expected: [
                new PixelRect(X: 0, Y: 0, CellWidth, CellHeight),
                new PixelRect(X: CellWidth, Y: 0, CellWidth, CellHeight),
                new PixelRect(X: 2 * CellWidth, Y: 0, CellWidth, CellHeight),
                new PixelRect(X: 3 * CellWidth, Y: 0, CellWidth, CellHeight),
            ],
            actual: idle.Select(f => f.Region)
        );
    }

    [Fact]
    public void TheHeroWalksOnFourFramesAlongTheSheetsSecondRow()
    {
        var walk = LoadHero().Animations[PlayerAnimations.Walk][0];

        Assert.Equal(
            expected: Enumerable.Range(
                start: 0,
                count: 4
            ).Select(i => new PixelRect(
                X: i * CellWidth,
                Y: CellHeight,
                CellWidth,
                CellHeight
            )),
            actual: walk.Select(f => f.Region)
        );
    }

    [Fact]
    public void EveryHeroFrameHasACentredHitboxInsideItsRegion()
    {
        foreach (var frame in EveryFrame())
        {
            Assert.InRange(actual: frame.Hitbox.X, low: 0, high: frame.Region.Width - frame.Hitbox.Width);
            Assert.InRange(actual: frame.Hitbox.Y, low: 0, high: frame.Region.Height - frame.Hitbox.Height);

            // The origin is under the middle of the hitbox, so the art lines up with the one fixed player box.
            Assert.Equal(expected: frame.Hitbox.X + frame.Hitbox.Width / 2, actual: frame.Origin.X);
        }
    }

    [Fact]
    public void EveryFramePutsItsFeetAtTheSameHeightFromTheOrigin()
    {
        // A hitbox's bottom is its frame's feet. Frames are drawn by their origin, so a different offset would lift or
        // sink the hero when the animation changes.
        Assert.All(
            collection: EveryFrame(),
            action: f => Assert.Equal(expected: 0, actual: f.Hitbox.Y + f.Hitbox.Height - f.Origin.Y)
        );
    }

    [Theory]
    [InlineData(PlayerAnimations.Attack)]
    [InlineData(PlayerAnimations.CrouchAttack)]
    public void AnAttackHasASwordHitboxInsideItsRegion(string animation)
    {
        var frames = new ActorSprite { Sheets = [LoadHero(), LoadHero("hero2")] }.FramesOf(animation);

        var swords = frames.Where(f => f.SecondaryHitbox is not null).ToList();

        Assert.NotEmpty(swords);
        Assert.All(
            collection: swords,
            action: f =>
            {
                var sword = f.SecondaryHitbox!.Value;
                Assert.InRange(actual: sword.X, low: 0, high: f.Region.Width - sword.Width);
                Assert.InRange(actual: sword.Y, low: 0, high: f.Region.Height - sword.Height);
            }
        );
    }
}
