namespace Beacon.SpriteStabilizer.Tests.Commands.Cli;

public class ParseArgumentsTests
{
    [Fact]
    public void Reads_the_command_sheet_animation_and_options()
    {
        var options = new ParseArguments().Execute(
            ["offsets", "orc.pixels.png", "idle", "--keyframe", "2", "--area", "1,2,3,4", "--range", "6", "--out", "pics"]
        ).Options!;

        Assert.Equal(expected: StabilizerCommand.Offsets, actual: options.Command);
        Assert.Equal(expected: "orc.pixels.png", actual: options.SheetPath);
        Assert.Equal(expected: "idle", actual: options.Animation);
        Assert.Equal(expected: 2, actual: options.Keyframe);
        Assert.Equal(expected: new PixelRect(X: 1, Y: 2, Width: 3, Height: 4), actual: options.Area);
        Assert.Equal(expected: 6, actual: options.Range);
        Assert.Equal(expected: "pics", actual: options.OutputFolder);
    }

    [Theory]
    [InlineData("shake", "s.png", "idle")]
    [InlineData("inspect", "s.png")]
    [InlineData("inspect", "s.png", "idle", "extra")]
    [InlineData("inspect", "s.png", "idle", "--nope", "1")]
    [InlineData("inspect", "s.png", "idle", "--scale", "0")]
    [InlineData("inspect", "s.png", "idle", "--scale")]
    [InlineData("offsets", "s.png", "idle")]
    [InlineData("offsets", "s.png", "idle", "--area", "1,2,3")]
    [InlineData("offsets", "s.png", "idle", "--area", "1,2,3,4", "--part", "body")]
    [InlineData("apply", "s.png", "idle", "--area", "1,2,3,4")]
    [InlineData("apply", "s.png", "idle", "--keyframe", "1")]
    public void Bad_arguments_give_an_error(params string[] args)
    {
        var parsed = new ParseArguments().Execute(args);

        Assert.Null(parsed.Options);
        Assert.False(string.IsNullOrWhiteSpace(parsed.Error));
    }

    [Fact]
    public void Help_gives_neither_options_nor_an_error()
    {
        var parsed = new ParseArguments().Execute(["--help"]);

        Assert.Null(parsed.Options);
        Assert.Null(parsed.Error);
    }
}
