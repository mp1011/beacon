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
            [PlayerAnimations.Crouch, PlayerAnimations.CrouchAttack, PlayerAnimations.Turn],
            name => Assert.Equal(4, second[name][0].Count));
        Assert.Empty(second.Keys.Intersect(LoadHero().Animations.Keys));
    }

    [Theory]
    [InlineData(PlayerAnimations.Idle, SpriteSheet.DefaultFrameDuration)]
    [InlineData(PlayerAnimations.Walk, SpriteSheet.DefaultFrameDuration)]
    [InlineData(PlayerAnimations.Jump, SpriteSheet.DefaultFrameDuration)]
    [InlineData(PlayerAnimations.Crouch, SpriteSheet.DefaultFrameDuration)]
    [InlineData(PlayerAnimations.Turn, 2)]
    [InlineData(PlayerAnimations.Attack, 3)]
    [InlineData(PlayerAnimations.CrouchAttack, 3)]
    public void EveryFrameOfAHeroAnimationLastsItsIntendedSteps(string animation, int steps)
    {
        var sprite = new ActorSprite { Sheets = [LoadHero(), LoadHero("hero2")], Animation = animation };

        Assert.All(Enumerable.Range(0, sprite.Frames.Count), frame =>
        {
            sprite.Frame = frame;
            Assert.Equal(steps, sprite.FrameDuration);
        });
        Assert.NotEmpty(sprite.Frames);
    }

    [Fact]
    public void TheHeroIdlesOnFourFramesAlongTheSheetsFirstRow()
    {
        var idle = LoadHero().Animations[PlayerAnimations.Idle][0];

        Assert.Equal(
            [
                new PixelRect(0, 0, CellWidth, CellHeight),
                new PixelRect(CellWidth, 0, CellWidth, CellHeight),
                new PixelRect(2 * CellWidth, 0, CellWidth, CellHeight),
                new PixelRect(3 * CellWidth, 0, CellWidth, CellHeight),
            ],
            idle.Select(f => f.Region));
    }

    [Fact]
    public void TheHeroWalksOnFourFramesAlongTheSheetsSecondRow()
    {
        var walk = LoadHero().Animations[PlayerAnimations.Walk][0];

        Assert.Equal(
            Enumerable.Range(0, 4).Select(i => new PixelRect(i * CellWidth, CellHeight, CellWidth, CellHeight)),
            walk.Select(f => f.Region));
    }

    [Fact]
    public void EveryHeroFrameHasACentredHitboxInsideItsRegion()
    {
        foreach (var frame in EveryFrame())
        {
            Assert.InRange(frame.Hitbox.X, 0, frame.Region.Width - frame.Hitbox.Width);
            Assert.InRange(frame.Hitbox.Y, 0, frame.Region.Height - frame.Hitbox.Height);

            // The origin is under the middle of the hitbox, so the art lines up with the one fixed player box.
            Assert.Equal(frame.Hitbox.X + frame.Hitbox.Width / 2, frame.Origin.X);
        }
    }

    [Fact]
    public void EveryFramePutsItsFeetAtTheSameHeightFromTheOrigin()
    {
        // A hitbox's bottom is its frame's feet. Frames are drawn by their origin, so a different offset would lift or
        // sink the hero when the animation changes.
        Assert.All(EveryFrame(), f => Assert.Equal(0, f.Hitbox.Y + f.Hitbox.Height - f.Origin.Y));
    }

    [Theory]
    [InlineData(PlayerAnimations.Attack)]
    [InlineData(PlayerAnimations.CrouchAttack)]
    public void AnAttackHasASwordHitboxInsideItsRegion(string animation)
    {
        var frames = new ActorSprite { Sheets = [LoadHero(), LoadHero("hero2")] }.FramesOf(animation);

        var swords = frames.Where(f => f.SecondaryHitbox is not null).ToList();

        Assert.NotEmpty(swords);
        Assert.All(swords, f =>
        {
            var sword = f.SecondaryHitbox!.Value;
            Assert.InRange(sword.X, 0, f.Region.Width - sword.Width);
            Assert.InRange(sword.Y, 0, f.Region.Height - sword.Height);
        });
    }
}
