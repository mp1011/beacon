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
        Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void ShowsTheChosenJsonWithTheImageBesideIt()
    {
        _open.Execute(_state, Sheet("first", "hero.pixels.json", 128));

        var second = Sheet("second", "hero2.pixels.json", 64);
        _state.Dirty = true;
        _open.Execute(_state, second);

        Assert.Equal(second, _state.Document.Path);
        Assert.Equal("crouch", _state.AnimationName);
        Assert.Equal(new Size(64, 192), _state.ImageSize);
        Assert.Equal(64, _sheet.Image?.Width);
        Assert.False(_state.Dirty);
    }

    [Fact]
    public void ASheetWithoutAnImageLeavesTheOpenOne()
    {
        var first = Sheet("first", "hero.pixels.json", 128);
        _open.Execute(_state, first);
        var lonely = Path.Combine(_folder, "lonely.json");
        File.Copy(Path.Combine(AppContext.BaseDirectory, "hero2.pixels.json"), lonely);

        Assert.Throws<FileNotFoundException>(() => _open.Execute(_state, lonely));

        Assert.Equal(first, _state.Document.Path);
        Assert.Equal(128, _sheet.Image?.Width);
    }

    private string Sheet(string name, string source, int imageWidth)
    {
        var json = Path.Combine(_folder, name + ".json");
        File.Copy(Path.Combine(AppContext.BaseDirectory, source), json);
        using var image = new Bitmap(imageWidth, 192);
        image.Save(Path.ChangeExtension(json, ".png"), ImageFormat.Png);
        return json;
    }
}
