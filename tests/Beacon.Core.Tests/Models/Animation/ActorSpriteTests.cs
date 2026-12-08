namespace Beacon.Core.Tests.Models.Animation;

public class ActorSpriteTests
{
    private static readonly SpriteFrame First = new(new PixelRect(0, 0, 1, 1), default, default);
    private static readonly SpriteFrame Second = new(new PixelRect(1, 0, 1, 1), default, default);

    private readonly ActorSprite _sprite = new()
    {
        Sheets =
        [
            Sheet("one.png", ("idle", First)),
            Sheet("two.png", ("idle", Second), ("turn", Second)),
        ],
    };

    [Fact]
    public void AnAnimationIsFoundInWhicheverSheetHasIt()
    {
        Assert.Equal([Second], _sprite.FramesOf("turn"));
        Assert.Equal("two.png", _sprite.SheetOf("turn")?.Image);
    }

    [Fact]
    public void ANameInTwoSheetsComesFromTheFirst()
    {
        Assert.Equal([First], _sprite.FramesOf("idle"));
        Assert.Equal("one.png", _sprite.SheetOf("idle")?.Image);
    }

    [Fact]
    public void AnUnknownAnimationHasNoSheetOrFrames()
    {
        Assert.Null(_sprite.SheetOf("hurt"));
        Assert.Empty(_sprite.FramesOf("hurt"));
    }

    [Theory]
    [InlineData(2, 3, 4, 2)]
    [InlineData(null, 3, 4, 3)]
    [InlineData(null, null, 4, 4)]
    [InlineData(null, null, null, SpriteSheet.DefaultFrameDuration)]
    public void AFramesDurationIsTheMostSpecificOneFilledIn(int? frame, int? animation, int? sheet, int expected)
    {
        var durations = new Dictionary<string, int>();
        if (animation is { } steps)
        {
            durations["idle"] = steps;
        }

        _sprite.Sheets = [new SpriteSheet(TestSpriteSheets.Of("idle", First with { Duration = frame }).Animations, duration: sheet, animationDurations: durations)];
        _sprite.Animation = "idle";

        Assert.Equal(expected, _sprite.FrameDuration);
    }

    private static SpriteSheet Sheet(string image, params (string Name, SpriteFrame Frame)[] animations) => new(
        animations.ToDictionary(a => a.Name, a => (IReadOnlyList<IReadOnlyList<SpriteFrame>>)[[a.Frame]]),
        image);
}
