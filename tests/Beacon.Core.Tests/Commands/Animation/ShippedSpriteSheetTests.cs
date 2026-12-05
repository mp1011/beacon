namespace Beacon.Core.Tests.Commands.Animation;

/// <summary>Checks the hero sprite sheet data that Beacon.Web embeds (linked into the test output).</summary>
public class ShippedSpriteSheetTests
{
    private const int CellWidth = 256;
    private const int CellHeight = 384;

    private static SpriteSheet LoadHero() =>
        new ParseSpriteSheet().Execute(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "hero.json")));

    [Fact]
    public void TheHeroIdlesOnFourFramesAlongTheSheetsFirstRow()
    {
        var idle = LoadHero().Animations[PlayerSprite.Animation][0];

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
    public void EveryHeroFrameHasAHitboxInsideItsCellThatScalesEvenlyToThePlayer()
    {
        var player = new Player();

        foreach (var frame in LoadHero().Animations.Values.SelectMany(v => v[0]))
        {
            Assert.Equal(0, frame.Region.X % CellWidth);
            Assert.Equal(0, frame.Region.Y % CellHeight);
            Assert.InRange(frame.Hitbox.X, 0, frame.Region.Width - frame.Hitbox.Width);
            Assert.InRange(frame.Hitbox.Y, 0, frame.Region.Height - frame.Hitbox.Height);

            // Same whole-number scale on both axes, so the art is not stretched.
            Assert.Equal(0, frame.Hitbox.Width % player.Width);
            Assert.Equal(0, frame.Hitbox.Height % player.Height);
            Assert.Equal(frame.Hitbox.Width / player.Width, frame.Hitbox.Height / player.Height);

            // The player's position is the hitbox's top-left.
            Assert.Equal(new PixelPoint(frame.Hitbox.X, frame.Hitbox.Y), frame.Origin);
        }
    }
}
