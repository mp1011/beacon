namespace Beacon.AnimationEditor.Tests.Commands.Files;

public sealed class OpenSpriteSheetTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("beacon-editor-").FullName;
    private readonly SheetImage _sheet = new();
    private readonly EditorState _state = new();
    private readonly OpenSpriteSheet _open;

    public OpenSpriteSheetTests() => _open = new(new OpenAnimationDocument(new ParseSpriteSheet()), _sheet);

    public void Dispose()
    {
        _sheet.Dispose();
        Directory.Delete(path: _folder, recursive: true);
    }

    [Fact]
    public void ShowsTheChosenJsonWithTheImageBesideIt()
    {
        _open.Execute(_state, jsonPath: Sheet(name: "first", source: "hero.pixels.json", imageWidth: 128));

        var second = Sheet(name: "second", source: "hero2.pixels.json", imageWidth: 64);
        _state.Dirty = true;
        _open.Execute(_state, jsonPath: second);

        Assert.Equal(expected: second, actual: _state.Document.Path);
        Assert.Equal(expected: "crouch", actual: _state.AnimationName);
        Assert.Equal(expected: new Size(width: 64, height: 192), actual: _state.ImageSize);
        Assert.Equal(expected: 64, actual: _sheet.Image?.Width);
        Assert.False(_state.Dirty);
    }

    [Fact]
    public void ASheetWithoutAnImageLeavesTheOpenOne()
    {
        var first = Sheet(name: "first", source: "hero.pixels.json", imageWidth: 128);
        _open.Execute(_state, jsonPath: first);
        var lonely = Path.Combine(_folder, "lonely.json");
        File.Copy(sourceFileName: Path.Combine(AppContext.BaseDirectory, "hero2.pixels.json"), destFileName: lonely);

        Assert.Throws<FileNotFoundException>(() => _open.Execute(_state, jsonPath: lonely));

        Assert.Equal(expected: first, actual: _state.Document.Path);
        Assert.Equal(expected: 128, actual: _sheet.Image?.Width);
    }

    private string Sheet(string name, string source, int imageWidth)
    {
        var json = Path.Combine(_folder, name + ".json");
        File.Copy(sourceFileName: Path.Combine(AppContext.BaseDirectory, source), destFileName: json);
        using var image = new Bitmap(imageWidth, height: 192);
        image.Save(filename: Path.ChangeExtension(path: json, extension: ".png"), ImageFormat.Png);
        return json;
    }
}
