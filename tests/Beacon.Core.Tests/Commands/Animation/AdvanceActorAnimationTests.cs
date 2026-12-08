namespace Beacon.Core.Tests.Commands.Animation;

public class AdvanceActorAnimationTests
{
    private readonly ActorSprite _sprite = new() { Sheet = TestSpriteSheets.Idle(3), Animation = PlayerAnimations.Idle };

    private void Step(int count)
    {
        var advance = new AdvanceActorAnimation(_sprite);
        for (var i = 0; i < count; i++)
        {
            advance.Execute();
        }
    }

    [Fact]
    public void EachFrameShowsForAConstantNumberOfSteps()
    {
        Step(ActorSprite.FrameSteps - 1);
        Assert.Equal(0, _sprite.Frame);

        Step(1);
        Assert.Equal(1, _sprite.Frame);

        Step(ActorSprite.FrameSteps);
        Assert.Equal(2, _sprite.Frame);
    }

    [Fact]
    public void TheAnimationLoopsBackToTheFirstFrameAfterTheLast()
    {
        Step(3 * ActorSprite.FrameSteps);
        Assert.Equal(0, _sprite.Frame);

        Step(ActorSprite.FrameSteps);
        Assert.Equal(1, _sprite.Frame);
    }

    [Fact]
    public void ANonLoopingAnimationStopsOnItsLastFrameAndFinishes()
    {
        _sprite.Loops = false;

        Step(3 * ActorSprite.FrameSteps - 1);
        Assert.Equal((2, false), (_sprite.Frame, _sprite.Finished));

        Step(1);
        Step(5 * ActorSprite.FrameSteps);
        Assert.Equal((2, true), (_sprite.Frame, _sprite.Finished));
    }

    [Fact]
    public void AHeldAnimationStaysOnItsHoldFrame()
    {
        _sprite.HoldFrame = 1;

        Step(5 * ActorSprite.FrameSteps);

        Assert.Equal(1, _sprite.Frame);
    }

    [Fact]
    public void NothingHappensBeforeASheetIsLoaded()
    {
        _sprite.Sheet = SpriteSheet.Empty;

        Step(3 * ActorSprite.FrameSteps);

        Assert.Equal((0, 0), (_sprite.Frame, _sprite.StepsOnFrame));
    }
}
