namespace Beacon.AnimationEditor.Tests.Commands.Files;

public class OpenAnimationDocumentTests
{
    [Fact]
    public void ShowsTheFirstFrameOfTheFirstAnimation()
    {
        var state = TestSheets.State(EditMode.Hitbox);
        state.FrameIndex = 2;
        state.Dirty = true;

        new OpenAnimationDocument(new ParseSpriteSheet()).Execute(state, TestSheets.HeroJsonPath, new Size(128, 192));

        Assert.Equal(TestSheets.HeroJsonPath, state.Document.Path);
        Assert.Equal(["idle", "walk", "jump", "attack"], state.Document.Animations.Keys);
        Assert.Equal("idle", state.AnimationName);
        Assert.Equal(0, state.FrameIndex);
        Assert.Equal(new Size(128, 192), state.ImageSize);
        Assert.Equal(new PixelRect(0, 0, 32, 48), state.Frames[0].Region);
        Assert.False(state.Dirty);
    }
}
