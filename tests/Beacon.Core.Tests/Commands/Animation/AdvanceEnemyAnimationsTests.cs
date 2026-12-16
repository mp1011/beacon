namespace Beacon.Core.Tests.Commands.Animation;

public class AdvanceEnemyAnimationsTests
{
    private static void ShowTwoFrames(IAnimated actor)
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 8, Height: 8),
            Hitbox: new PixelRect(X: 0, Y: 0, Width: 8, Height: 8),
            Origin: new PixelPoint(X: 4, Y: 4)
        );
        actor.Sprite.Sheets = [TestSpriteSheets.Of(EnemyAnimations.Flying, frame, frame)];
        actor.Sprite.Animation = EnemyAnimations.Flying;
    }

    [Fact]
    public void SteppingLongEnoughShowsTheNextFrameOfEveryEnemyOfEveryKind()
    {
        var orc = new Orc();
        var jawBat = new JawBat();
        ShowTwoFrames(orc);
        ShowTwoFrames(jawBat);
        var roster = TestRosters.Of(orc);
        roster.JawBats.Add(jawBat);
        var advance = new AdvanceEnemyAnimations(roster);

        for (var step = 0; step <= jawBat.Sprite.FrameDuration; step++)
        {
            advance.Execute();
        }

        Assert.Equal(expected: (1, 1), actual: (orc.Sprite.Frame, jawBat.Sprite.Frame));
    }
}
