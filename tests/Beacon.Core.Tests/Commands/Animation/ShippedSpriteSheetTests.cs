namespace Beacon.Core.Tests.Commands.Animation;

/// <summary>Checks the hero sprite sheet data that Beacon.Web embeds (linked into the test output).</summary>
public class ShippedSpriteSheetTests
{
    private const int CellWidth = 32;
    private const int CellHeight = 48;

    private static SpriteSheet LoadHero() =>
        new ParseSpriteSheet().Execute(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "hero.pixels.json")));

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
    public void EveryHeroFrameHasAPlayerSizedHitboxInsideItsCell()
    {
        var player = new Player();

        foreach (var frame in LoadHero().Animations.Values.SelectMany(v => v[0]))
        {
            Assert.Equal(0, frame.Region.X % CellWidth);
            Assert.Equal(0, frame.Region.Y % CellHeight);
            Assert.InRange(frame.Hitbox.X, 0, frame.Region.Width - frame.Hitbox.Width);
            Assert.InRange(frame.Hitbox.Y, 0, frame.Region.Height - frame.Hitbox.Height);

            // The sheet is at true pixel size: one sprite pixel is one world pixel.
            Assert.Equal((player.Width, player.Height), (frame.Hitbox.Width, frame.Hitbox.Height));

            // The origin is horizontally centred in every cell, so frames line up from side to side.
            Assert.Equal(CellWidth / 2, frame.Origin.X);
        }
    }

    [Fact]
    public void IdleAndWalkFramesPutTheirFeetAtTheSameHeightFromTheOrigin()
    {
        var animations = LoadHero().Animations;
        var frames = animations[PlayerAnimations.Idle][0].Concat(animations[PlayerAnimations.Walk][0]);

        // A hitbox's bottom is its frame's feet. Frames are drawn by their origin, so a different offset would lift or
        // sink the hero when the animation changes.
        Assert.All(frames, f => Assert.Equal(-2, f.Hitbox.Y + f.Hitbox.Height - f.Origin.Y));
    }
}
