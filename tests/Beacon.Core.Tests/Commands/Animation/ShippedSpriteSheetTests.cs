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

            // The origin is a point fixed across frames: the bottom-middle of the cell.
            Assert.Equal(new PixelPoint(CellWidth / 2, CellHeight), frame.Origin);
        }
    }
}
