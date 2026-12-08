namespace Beacon.Core.Tests.Commands.Animation;

public class AdvanceActorAnimationTests
{
    private readonly ActorSprite _sprite = new() { Sheets = [TestSpriteSheets.Idle(3)], Animation = PlayerAnimations.Idle };

    private void Step(int count)
    {
        var advance = new AdvanceActorAnimation(_sprite);
        for (var i = 0; i < count; i++)
        {
            advance.Execute();
        }
    }

    [Fact]
    public void EachFrameShowsForExactlyItsDurationCountingTheStepThatStartedIt()
    {
        Step(SpriteSheet.DefaultFrameDuration);
        Assert.Equal(0, _sprite.Frame);

        Step(1);
        Assert.Equal(1, _sprite.Frame);

        Step(SpriteSheet.DefaultFrameDuration - 1);
        Assert.Equal(1, _sprite.Frame);

        Step(1);
        Assert.Equal(2, _sprite.Frame);
    }

    [Fact]
    public void TheAnimationLoopsBackToTheFirstFrameAfterTheLast()
    {
        Step(3 * SpriteSheet.DefaultFrameDuration + 1);
        Assert.Equal(0, _sprite.Frame);

        Step(SpriteSheet.DefaultFrameDuration);
        Assert.Equal(1, _sprite.Frame);
    }

    [Fact]
    public void EachFrameLastsItsOwnDuration()
    {
        var first = TestSpriteSheets.Idle(1).Animations[PlayerAnimations.Idle][0][0];
        _sprite.Sheets = [TestSpriteSheets.Of(PlayerAnimations.Idle, first with { Duration = 1 }, first with { Duration = 3 })];

        var shown = new List<int>();
        for (var i = 0; i < 6; i++)
        {
            Step(1);
            shown.Add(_sprite.Frame);
        }

        Assert.Equal([0, 1, 1, 1, 0, 1], shown);
    }

    [Fact]
    public void ANonLoopingAnimationStopsOnItsLastFrameAndFinishes()
    {
        _sprite.Loops = false;

        Step(3 * SpriteSheet.DefaultFrameDuration - 1);
        Assert.Equal((2, false), (_sprite.Frame, _sprite.Finished));

        Step(1);
        Step(5 * SpriteSheet.DefaultFrameDuration);
        Assert.Equal((2, true), (_sprite.Frame, _sprite.Finished));
    }

    [Fact]
    public void AHeldAnimationStaysOnItsHoldFrame()
    {
        _sprite.HoldFrame = 1;

        Step(5 * SpriteSheet.DefaultFrameDuration);

        Assert.Equal(1, _sprite.Frame);
    }

    [Fact]
    public void NothingHappensBeforeASheetIsLoaded()
    {
        _sprite.Sheets = [];

        Step(3 * SpriteSheet.DefaultFrameDuration);

        Assert.Equal((0, 0), (_sprite.Frame, _sprite.StepsOnFrame));
    }
}
