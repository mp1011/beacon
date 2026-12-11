namespace Beacon.AnimationEditor.Tests.Commands.Files;

public class LocateHeroSheetTests
{
    [Fact]
    public void FindsTheShippedSheetAboveTheBuildOutput()
    {
        var path = new LocateHeroSheet().Execute(AppContext.BaseDirectory);

        Assert.True(File.Exists(path));
        Assert.EndsWith(expectedEndString: Path.Combine("src", "Content", "hero.pixels.json"), actualString: path);
    }

    [Fact]
    public void FailsOutsideTheRepository() =>
        Assert.Throws<FileNotFoundException>(() => new LocateHeroSheet().Execute(Path.GetPathRoot(AppContext.BaseDirectory)!));
}
