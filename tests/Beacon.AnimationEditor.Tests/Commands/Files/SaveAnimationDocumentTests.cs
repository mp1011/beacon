namespace Beacon.AnimationEditor.Tests.Commands.Files;

public sealed class SaveAnimationDocumentTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"beacon-editor-{Guid.NewGuid():N}.json");

    public void Dispose() => File.Delete(_path);

    [Fact]
    public void KeepsTheDurationsOfTheOpenedFile()
    {
        File.WriteAllText(
            _path,
            contents: """
                { "duration": 6, "animations": { "one": { "duration": 4, "cells": [[
                    { "region": "1,2,3,4", "hitbox": "5,6,7,8", "origin": "9,10", "duration": 3 }
                ]] } } }
                """
        );
        var open = new OpenAnimationDocument(new ParseSpriteSheet());
        var state = new EditorState();
        open.Execute(state, jsonPath: _path, imageSize: new Size(width: 128, height: 192));

        new SaveAnimationDocument(new FormatAnimationJson()).Execute(state);

        var reopened = new EditorState();
        open.Execute(state: reopened, jsonPath: _path, imageSize: new Size(width: 128, height: 192));
        Assert.Equal(expected: 6, actual: reopened.Document.Duration);
        Assert.Equal(expected: 4, actual: reopened.Document.AnimationDurations["one"]);
        Assert.Equal(expected: 3, actual: reopened.Document.Animations["one"][0][0].Duration);
    }

    [Fact]
    public void WritesTheEditsAndClearsTheUnsavedFlag()
    {
        File.Copy(sourceFileName: TestSheets.HeroJsonPath, destFileName: _path);
        var open = new OpenAnimationDocument(new ParseSpriteSheet());
        var state = new EditorState();
        open.Execute(state, jsonPath: _path, imageSize: new Size(width: 128, height: 192));
        new SelectAnimation().Execute(state, animationName: "walk");
        var edited = state.Frames[1] with { Origin = new PixelPoint(X: 3, Y: 4) };
        state.Frames[1] = edited;
        state.Dirty = true;

        new SaveAnimationDocument(new FormatAnimationJson()).Execute(state);

        Assert.False(state.Dirty);
        var reopened = new EditorState();
        open.Execute(state: reopened, jsonPath: _path, imageSize: new Size(width: 128, height: 192));
        Assert.Equal(expected: edited, actual: reopened.Document.Animations["walk"][0][1]);
    }
}
