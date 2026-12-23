namespace Beacon.SpriteStabilizer.Tests.Commands.Cli;

/// <summary>End to end through the real container, over a synthetic sheet in a temp directory.</summary>
public class RunStabilizerTests : IDisposable
{
    private const string Json = """
        { "animations": {
            "idle": { "cells": [[
              { "region": "0,0,4,3", "hitbox": "0,0,4,3", "origin": "2,3" },
              { "region": "4,0,4,3", "hitbox": "0,0,4,3", "origin": "2,3" } ]] },
            "walk": { "cells": [[ { "region": "0,3,8,1", "hitbox": "0,0,8,1", "origin": "4,1" } ]] } } }
        """;

    private const string Recipe = """
        { "animations": { "idle": {
            "keyframe": 0,
            "parts": [ { "name": "head", "mask": { "0-1": "0-3" }, "offsets": ["0,0", "0,1"] } ] } } }
        """;

    private static readonly string[] Generated = [".ab.....", ".cd..ax.", ".ee..yd.", "mnopqrst"];
    private static readonly string[] Stabilized = [".ab.....", ".cd..ab.", ".ee..cd.", "mnopqrst"];

    private readonly string _directory = Directory.CreateTempSubdirectory("stabilizer-").FullName;
    private readonly ServiceProvider _provider = new ServiceCollection().AddSpriteStabilizer().BuildServiceProvider();

    public RunStabilizerTests()
    {
        new SaveRgbaImage().Execute(image: TextSprite.Draw(Generated), path: PathOf("orc.pixels.png"));
        File.WriteAllText(path: PathOf("orc.pixels.json"), contents: Json);
        File.WriteAllText(path: PathOf("orc.pixels.stabilize.json"), contents: Recipe);
    }

    public void Dispose()
    {
        _provider.Dispose();
        Directory.Delete(path: _directory, recursive: true);
    }

    private string PathOf(string name) => Path.Combine(_directory, name);

    private string[] Sheet(string name = "orc.pixels.png") => TextSprite.Read(new LoadRgbaImage().Execute(PathOf(name)));

    private (int Code, string Output, string Error) Run(StabilizerCommand command, string animation = "idle")
    {
        var (output, error) = (new StringWriter(), new StringWriter());
        var options = new StabilizerOptions(command, SheetPath: PathOf("orc.pixels.png"), animation)
        {
            OutputFolder = PathOf("pictures"),
            Area = new PixelRect(X: 0, Y: 0, Width: 4, Height: 2),
        };
        var code = _provider.GetRequiredService<RunStabilizer>().Execute(options, output, error);
        return (code, output.ToString(), error.ToString());
    }

    [Fact]
    public void Apply_rebuilds_the_animation_keeps_an_untouched_copy_and_draws_the_comparison()
    {
        var (code, _, error) = Run(StabilizerCommand.Apply);

        Assert.Equal(expected: "", actual: error);
        Assert.Equal(expected: 0, actual: code);
        Assert.Equal(expected: Stabilized, actual: Sheet());
        Assert.Equal(expected: Generated, actual: Sheet("orc.pixels.original.png"));
        Assert.Equal(expected: Json, actual: File.ReadAllText(PathOf("orc.pixels.json")));
        Assert.Equal(
            expected: ["orc.pixels.idle.compare.gif", "orc.pixels.idle.compare.png"],
            actual: Directory.GetFiles(PathOf("pictures")).Select(Path.GetFileName).Order()
        );
    }

    [Fact]
    public void Applying_twice_equals_applying_once()
    {
        Run(StabilizerCommand.Apply);
        var once = File.ReadAllBytes(PathOf("orc.pixels.png"));
        Run(StabilizerCommand.Apply);

        Assert.Equal(expected: once, actual: File.ReadAllBytes(PathOf("orc.pixels.png")));
    }

    [Fact]
    public void A_changed_recipe_starts_from_the_untouched_copy_again()
    {
        Run(StabilizerCommand.Apply);
        File.WriteAllText(
            path: PathOf("orc.pixels.stabilize.json"),
            contents: """{ "animations": { "idle": { "keyframe": 0 } } }"""
        );
        Run(StabilizerCommand.Apply);

        Assert.Equal(expected: Generated, actual: Sheet());
    }

    [Fact]
    public void A_bad_recipe_changes_nothing()
    {
        File.WriteAllText(
            path: PathOf("orc.pixels.stabilize.json"),
            contents: Recipe.Replace(oldValue: "0-3", newValue: "0-9")
        );

        var (code, _, error) = Run(StabilizerCommand.Apply);

        Assert.Equal(expected: 1, actual: code);
        Assert.Contains(expectedSubstring: "head", actualString: error);
        Assert.Equal(expected: Generated, actual: Sheet());
        Assert.False(File.Exists(PathOf("orc.pixels.original.png")));
    }

    [Fact]
    public void An_untouched_copy_of_another_size_is_refused()
    {
        new SaveRgbaImage().Execute(image: TextSprite.Draw("ab"), path: PathOf("orc.pixels.original.png"));

        var (code, _, error) = Run(StabilizerCommand.Apply);

        Assert.Equal(expected: 1, actual: code);
        Assert.Contains(expectedSubstring: "orc.pixels.original.png", actualString: error);
        Assert.Equal(expected: Generated, actual: Sheet());
    }

    [Fact]
    public void Check_reports_the_differences_before_apply_and_none_after()
    {
        var before = Run(StabilizerCommand.Check);
        Run(StabilizerCommand.Apply);
        var after = Run(StabilizerCommand.Check);

        Assert.Contains(expectedSubstring: "frame 1 head: 2 of 8 pixels differ", actualString: before.Output);
        Assert.Contains(expectedSubstring: "frame 1 head: 0 of 8 pixels differ", actualString: after.Output);
    }

    [Fact]
    public void Check_works_on_an_animation_with_no_recipe()
    {
        var (code, output, _) = Run(StabilizerCommand.Check, animation: "walk");

        Assert.Equal(expected: 0, actual: code);
        Assert.Contains(expectedSubstring: "no recipe", actualString: output);
    }

    [Fact]
    public void Inspect_prints_the_pixel_map_and_draws_the_frames()
    {
        var (code, output, _) = Run(StabilizerCommand.Inspect);

        Assert.Equal(expected: 0, actual: code);
        Assert.Contains(expectedSubstring: "frame 1", actualString: output);
        Assert.True(File.Exists(PathOf(Path.Combine("pictures", "orc.pixels.idle.frames.png"))));
        Assert.Equal(expected: Generated, actual: Sheet());
    }

    [Fact]
    public void Offsets_reports_the_best_offset_of_the_area_per_frame()
    {
        var (code, output, _) = Run(StabilizerCommand.Offsets);

        Assert.Equal(expected: 0, actual: code);
        Assert.Matches(expectedRegexPattern: @"frame 1: 0,1 ", actualString: output);
    }

    [Fact]
    public void An_unknown_animation_lists_the_ones_there_are()
    {
        var (code, _, error) = Run(StabilizerCommand.Inspect, animation: "run");

        Assert.Equal(expected: 1, actual: code);
        Assert.Contains(expectedSubstring: "idle, walk", actualString: error);
    }

    [Fact]
    public void A_missing_sheet_returns_1_with_a_message()
    {
        File.Delete(PathOf("orc.pixels.png"));

        var (code, _, error) = Run(StabilizerCommand.Inspect);

        Assert.Equal(expected: 1, actual: code);
        Assert.Contains(expectedSubstring: "orc.pixels.png", actualString: error);
    }
}
