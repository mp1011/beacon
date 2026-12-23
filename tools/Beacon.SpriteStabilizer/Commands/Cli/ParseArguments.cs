namespace Beacon.SpriteStabilizer.Commands.Cli;

/// <summary>Turns command-line arguments into options.</summary>
public sealed class ParseArguments
{
    public const string Usage = """
        Usage: Beacon.SpriteStabilizer <command> <sheet.pixels.png> <animation> [options]

        Makes the parts of a generated animation that should not be redrawn the same pixels in every frame, following a
        recipe in <sheet>.stabilize.json. Frames are numbered from 0, and pixels from their frame's top left.

        Commands:
          inspect   Print the frames as a letter per color, and draw them enlarged.
          offsets   Find how far an area of the keyframe moves to each other frame (--area or --part).
          apply     Rebuild the frames into the sheet, from the untouched copy in <sheet>.original.png, which the first
                    run makes. Draws the generated and stabilized frames side by side, still and moving.
          check     Count each part's pixels that still differ, and find frames of one shape a pixel or two apart.

        Options:
          --out <folder>     Where the pictures go. Default: beacon-sprite-stabilizer in the temp folder.
          --scale <n>        Screen pixels per art pixel in them (1..32). Default: 10.
          --area <x,y,w,h>   offsets: the area to follow, in the keyframe.
          --part <name>      offsets: follow a part of the recipe instead.
          --range <n>        offsets: the farthest move tried, each way (1..32). Default: 4.
          --keyframe <n>     offsets with --area: the frame it is in. Default: the recipe's, else 0.
          --help             Show this text.
        """;

    private const int MaxSize = 32;

    public ParsedArguments Execute(IReadOnlyList<string> args)
    {
        if (args.Any(arg => arg is "--help" or "-h"))
        {
            return new ParsedArguments(Options: null, Error: null);
        }

        if (args.Count < 3 || args.Take(3).Any(arg => arg.StartsWith('-')))
        {
            return Fail("Give a command, a sheet and an animation, in that order, then any options.");
        }

        StabilizerCommand? command = args[0] switch
        {
            "inspect" => StabilizerCommand.Inspect,
            "offsets" => StabilizerCommand.Offsets,
            "apply" => StabilizerCommand.Apply,
            "check" => StabilizerCommand.Check,
            _ => null,
        };
        if (command is null)
        {
            return Fail($"Unknown command '{args[0]}'.");
        }

        var options = new StabilizerOptions(command.Value, SheetPath: args[1], Animation: args[2]);
        for (var i = 3; i < args.Count; i += 2)
        {
            if (i + 1 >= args.Count)
            {
                return Fail($"{args[i]} is not an option, or needs a value.");
            }

            if (Read(options, option: args[i], value: args[i + 1]) is not { } read)
            {
                return Fail($"Unknown option or bad value: {args[i]} {args[i + 1]}");
            }

            options = read;
        }

        return Misfit(options) is { } error ? Fail(error) : new ParsedArguments(options, Error: null);
    }

    private static StabilizerOptions? Read(StabilizerOptions options, string option, string value) => option switch
    {
        "--out" when value.Length > 0 => options with { OutputFolder = value },
        "--part" when value.Length > 0 => options with { Part = value },
        "--scale" when Number(value) is >= 1 and <= MaxSize and var scale => options with { Scale = scale },
        "--range" when Number(value) is >= 1 and <= MaxSize and var range => options with { Range = range },
        "--keyframe" when Number(value) is { } keyframe => options with { Keyframe = keyframe },
        "--area" when value.Split(',').Select(Number).ToList() is [{ } x, { } y, > 0 and var width, > 0 and var height] =>
            options with { Area = new PixelRect(x, y, width, height) },
        _ => null,
    };

    /// <summary>What is wrong with these options for this command, if anything.</summary>
    private static string? Misfit(StabilizerOptions options)
    {
        var finding = options.Command == StabilizerCommand.Offsets;
        if (finding && options.Area is null == options.Part is null)
        {
            return "offsets needs either --area or --part.";
        }

        if (!finding && (options.Area is not null || options.Part is not null))
        {
            return "--area and --part are only for offsets.";
        }

        return options.Keyframe is not null && options.Area is null
            ? "--keyframe is only for offsets with --area; otherwise the recipe gives it."
            : null;
    }

    private static int? Number(string text) => int.TryParse(
        s: text,
        NumberStyles.None,
        provider: CultureInfo.InvariantCulture,
        result: out var number
    ) ? number : null;

    private static ParsedArguments Fail(string error) => new(Options: null, error);
}
