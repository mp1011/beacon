namespace Beacon.AnimationEditor.Tests.Commands.Files;

public sealed class ResolveUnsavedChangesTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"beacon-editor-{Guid.NewGuid():N}.json");
    private readonly EditorState _state;
    private readonly ResolveUnsavedChanges _resolve = new(new SaveAnimationDocument(new FormatAnimationJson()));

    public ResolveUnsavedChangesTests()
    {
        _state = new EditorState { Document = new AnimationDocument(_path, TestSheets.State().Document.Animations), Dirty = true };
    }

    public void Dispose() => File.Delete(_path);

    [Fact]
    public void WithNothingUnsavedItGoesAheadWithoutAsking()
    {
        _state.Dirty = false;

        Assert.True(_resolve.Execute(_state, ask: () => throw new InvalidOperationException("asked")));
        Assert.False(File.Exists(_path));
    }

    [Theory]
    [InlineData(UnsavedChoice.Save, true, true)]
    [InlineData(UnsavedChoice.Discard, true, false)]
    [InlineData(UnsavedChoice.Cancel, false, false)]
    public void FollowsTheAnswer(UnsavedChoice choice, bool goesAhead, bool saved)
    {
        Assert.Equal(expected: goesAhead, actual: _resolve.Execute(_state, ask: () => choice));
        Assert.Equal(expected: saved, actual: File.Exists(_path));
    }
}
