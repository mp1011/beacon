namespace Beacon.Core.Tests.Commands.Animation;

public class AdvancePlayerAnimationTests
{
    private readonly PlayerSprite _sprite = new() { Sheet = TestSpriteSheets.Idle(3) };

    private void Step(int count)
    {
        var advance = new AdvancePlayerAnimation(_sprite);
        for (var i = 0; i < count; i++)
        {
            advance.Execute();
        }
    }

    [Fact]
    public void EachFrameShowsForAConstantNumberOfSteps()
    {
        Step(PlayerSprite.FrameSteps - 1);
        Assert.Equal(0, _sprite.Frame);

        Step(1);
        Assert.Equal(1, _sprite.Frame);

        Step(PlayerSprite.FrameSteps);
        Assert.Equal(2, _sprite.Frame);
    }

    [Fact]
    public void TheAnimationLoopsBackToTheFirstFrameAfterTheLast()
    {
        Step(3 * PlayerSprite.FrameSteps);
        Assert.Equal(0, _sprite.Frame);

        Step(PlayerSprite.FrameSteps);
        Assert.Equal(1, _sprite.Frame);
    }

    [Fact]
    public void NothingHappensBeforeASheetIsLoaded()
    {
        _sprite.Sheet = SpriteSheet.Empty;

        Step(3 * PlayerSprite.FrameSteps);

        Assert.Equal((0, 0), (_sprite.Frame, _sprite.StepsOnFrame));
    }
}
