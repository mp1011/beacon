namespace Beacon.Core.Tests.Models.Animation;

public class ActorSpriteTests
{
    private static readonly SpriteFrame First = new(
        Region: new PixelRect(X: 0, Y: 0, Width: 1, Height: 1),
        Hitbox: default,
        Origin: default
    );
    private static readonly SpriteFrame Second = new(
        Region: new PixelRect(X: 1, Y: 0, Width: 1, Height: 1),
        Hitbox: default,
        Origin: default
    );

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
        Assert.Equal(expected: [Second], actual: _sprite.FramesOf("turn"));
        Assert.Equal(expected: "two.png", actual: _sprite.SheetOf("turn")?.Image);
    }

    [Fact]
    public void ANameInTwoSheetsComesFromTheFirst()
    {
        Assert.Equal(expected: [First], actual: _sprite.FramesOf("idle"));
        Assert.Equal(expected: "one.png", actual: _sprite.SheetOf("idle")?.Image);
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

        _sprite.Sheets = [new SpriteSheet(
            TestSpriteSheets.Of("idle", First with { Duration = frame }).Animations,
            duration: sheet,
            animationDurations: durations
        )];
        _sprite.Animation = "idle";

        Assert.Equal(expected, actual: _sprite.FrameDuration);
    }

    [Fact]
    public void AnOverriddenDurationReplacesTheSheets()
    {
        _sprite.Animation = "idle";
        _sprite.FrameDurationOverride = SpriteSheet.DefaultFrameDuration + 1;

        Assert.Equal(expected: SpriteSheet.DefaultFrameDuration + 1, actual: _sprite.FrameDuration);
    }

    [Theory]
    [InlineData(0, 0f)]
    [InlineData(ActorSprite.HurtFlashSteps, 1f)]
    [InlineData(ActorSprite.HurtFlashFadeSteps, 1f)]
    [InlineData(ActorSprite.HurtFlashFadeSteps / 2, 0.5f)]
    public void TheHurtFlashIsAtFullStrengthThenFadesOut(int stepsLeft, float expected)
    {
        _sprite.HurtFlashStepsLeft = stepsLeft;

        Assert.Equal(expected, actual: _sprite.HurtFlashStrength);
    }

    [Fact]
    public void TheHurtFlashGoesThroughEveryHueOnceInOrder()
    {
        var hues = new List<int>();
        for (var left = ActorSprite.HurtFlashSteps - 1; left >= 0; left--)
        {
            _sprite.HurtFlashStepsLeft = left;
            hues.Add(_sprite.HurtFlashHue);
        }

        Assert.Equal(expected: Enumerable.Range(start: 0, count: ActorSprite.HurtFlashHues), actual: hues.Distinct());
        Assert.Equal(expected: hues.Order(), actual: hues);
    }

    private static SpriteSheet Sheet(string image, params (string Name, SpriteFrame Frame)[] animations) => new(
        animations.ToDictionary(
            keySelector: a => a.Name,
            elementSelector: a => (IReadOnlyList<IReadOnlyList<SpriteFrame>>)[[a.Frame]]
        ),
        image
    );
}
