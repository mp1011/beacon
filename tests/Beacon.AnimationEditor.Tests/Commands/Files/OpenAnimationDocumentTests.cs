namespace Beacon.AnimationEditor.Tests.Commands.Files;

public class OpenAnimationDocumentTests
{
    [Fact]
    public void ShowsTheFirstFrameOfTheFirstAnimation()
    {
        var state = TestSheets.State(EditMode.Hitbox);
        state.FrameIndex = 2;
        state.Dirty = true;

        new OpenAnimationDocument(new ParseSpriteSheet()).Execute(
            state,
            TestSheets.HeroJsonPath,
            imageSize: new Size(width: 128, height: 192)
        );

        Assert.Equal(expected: TestSheets.HeroJsonPath, actual: state.Document.Path);
        Assert.Equal(expected: ["idle", "walk", "jump", "attack"], actual: state.Document.Animations.Keys);
        Assert.Equal(expected: "idle", actual: state.AnimationName);
        Assert.Equal(expected: 0, actual: state.FrameIndex);
        Assert.Equal(expected: new Size(width: 128, height: 192), actual: state.ImageSize);
        Assert.Equal(expected: new PixelRect(X: 0, Y: 0, Width: 32, Height: 48), actual: state.Frames[0].Region);
        Assert.False(state.Dirty);
    }
}
