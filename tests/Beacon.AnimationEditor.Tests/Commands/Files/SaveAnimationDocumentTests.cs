namespace Beacon.AnimationEditor.Tests.Commands.Files;

public sealed class SaveAnimationDocumentTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"beacon-editor-{Guid.NewGuid():N}.json");

    public void Dispose() => File.Delete(_path);

    [Fact]
    public void KeepsTheDurationsOfTheOpenedFile()
    {
        File.WriteAllText(_path, """
            { "duration": 6, "animations": { "one": { "duration": 4, "cells": [[
                { "region": "1,2,3,4", "hitbox": "5,6,7,8", "origin": "9,10", "duration": 3 }
            ]] } } }
            """);
        var open = new OpenAnimationDocument(new ParseSpriteSheet());
        var state = new EditorState();
        open.Execute(state, _path, new Size(128, 192));

        new SaveAnimationDocument(new FormatAnimationJson()).Execute(state);

        var reopened = new EditorState();
        open.Execute(reopened, _path, new Size(128, 192));
        Assert.Equal(6, reopened.Document.Duration);
        Assert.Equal(4, reopened.Document.AnimationDurations["one"]);
        Assert.Equal(3, reopened.Document.Animations["one"][0][0].Duration);
    }

    [Fact]
    public void WritesTheEditsAndClearsTheUnsavedFlag()
    {
        File.Copy(TestSheets.HeroJsonPath, _path);
        var open = new OpenAnimationDocument(new ParseSpriteSheet());
        var state = new EditorState();
        open.Execute(state, _path, new Size(128, 192));
        new SelectAnimation().Execute(state, "walk");
        var edited = state.Frames[1] with { Origin = new PixelPoint(3, 4) };
        state.Frames[1] = edited;
        state.Dirty = true;

        new SaveAnimationDocument(new FormatAnimationJson()).Execute(state);

        Assert.False(state.Dirty);
        var reopened = new EditorState();
        open.Execute(reopened, _path, new Size(128, 192));
        Assert.Equal(edited, reopened.Document.Animations["walk"][0][1]);
    }
}
