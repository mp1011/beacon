namespace Beacon.AnimationEditor.Tests.Commands.Files;

public sealed class OpenAnimationDocumentTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"beacon-editor-{Guid.NewGuid():N}.json");

    public void Dispose() => File.Delete(_path);

    [Fact]
    public void ShowsTheFirstFrameOfTheFirstAnimation()
    {
        File.WriteAllText(_path, contents: TestSheets.Json("first", "second"));
        var state = TestSheets.State(EditMode.Hitbox);
        state.FrameIndex = 2;
        state.Dirty = true;

        new OpenAnimationDocument(new ParseSpriteSheet()).Execute(
            state,
            jsonPath: _path,
            imageSize: new Size(width: 128, height: 192)
        );

        Assert.Equal(expected: _path, actual: state.Document.Path);
        Assert.Equal(expected: ["first", "second"], actual: state.Document.Animations.Keys);
        Assert.Equal(expected: "first", actual: state.AnimationName);
        Assert.Equal(expected: 0, actual: state.FrameIndex);
        Assert.Equal(expected: new Size(width: 128, height: 192), actual: state.ImageSize);
        Assert.Equal(expected: new PixelRect(X: 0, Y: 0, Width: 32, Height: 48), actual: state.Frames[0].Region);
        Assert.False(state.Dirty);
    }
}
