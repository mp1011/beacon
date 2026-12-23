namespace Beacon.SpriteStabilizer.Tests.Commands.Sheets;

public class NameSheetFilesTests
{
    [Theory]
    [InlineData("orc.pixels.png")]
    [InlineData("orc.pixels.json")]
    public void The_image_or_its_json_names_the_whole_set(string given)
    {
        var files = new NameSheetFiles().Execute(Path.Combine("art", given));

        Assert.Equal(expected: Path.Combine("art", "orc.pixels.png"), actual: files.Image);
        Assert.Equal(expected: Path.Combine("art", "orc.pixels.json"), actual: files.Json);
        Assert.Equal(expected: Path.Combine("art", "orc.pixels.original.png"), actual: files.Original);
        Assert.Equal(expected: Path.Combine("art", "orc.pixels.stabilize.json"), actual: files.Recipe);
    }
}
