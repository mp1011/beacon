namespace Beacon.RegionEditor.Tests.Commands.Files;

public class LocateHudSheetTests
{
    [Fact]
    public void FindsTheSheetInTheRepositoryAbove()
    {
        using var root = new TestSheets.TempDirectory();
        root.File(name: "Beacon.slnx", text: "");
        var content = Directory.CreateDirectory(Path.Combine(root.Path, "src", "Content")).FullName;
        var sheet = Path.Combine(content, "hud.pixels.json");
        File.WriteAllText(path: sheet, contents: "{}");
        var start = Directory.CreateDirectory(Path.Combine(root.Path, "tools", "bin")).FullName;

        Assert.Equal(expected: sheet, actual: new LocateHudSheet().Execute(start));
    }

    [Fact]
    public void ThrowsWithoutARepositoryAbove()
    {
        using var root = new TestSheets.TempDirectory();

        Assert.Throws<FileNotFoundException>(() => new LocateHudSheet().Execute(root.Path));
    }
}
