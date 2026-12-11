namespace Beacon.PixelSnap.Commands.Cli;

/// <summary>Turns command-line arguments into options. Numbers use the invariant culture.</summary>
public sealed class ParseArguments
{
    public const string Usage = """
        Usage: Beacon.PixelSnap <image> [options]

        Turns upscaled, AI-generated "pixel art" into true pixel art: one output pixel per art pixel.
        Writes <image dir>/<name>.pixels.png and prints the grid it used.

        Options:
          --pixel-size <n>       Art pixel size in source pixels (2..64, may be fractional). Default: detected.
          --offset <x>,<y>       Grid offset in source pixels. Default: detected.
          --colors <auto|0|n>    Palette size (n up to 256). auto (default): smallest within --tolerance;
                                 0: no palette reduction.
          --tolerance <n>        RMS color error allowed by --colors auto (0..255). Default: 8.
          --alpha-threshold <n>  Alpha (0..255) at which a source pixel counts as opaque. Default: 128.
          --debug                Also write <name>.grid.png: the source with the grid drawn on it.
          --help                 Show this text.
        """;

    public const int MaxColors = 256;

    public ParsedArguments Execute(IReadOnlyList<string> args)
    {
        string? path = null;
        var options = new PixelSnapOptions("");
        for (var i = 0; i < args.Count; i++)
        {
            var arg = args[i];
            if (arg is "--help" or "-h")
            {
                return new ParsedArguments(Options: null, Error: null);
            }

            if (arg == "--debug")
            {
                options = options with { Debug = true };
                continue;
            }

            if (!arg.StartsWith(value: "--", comparisonType: StringComparison.Ordinal))
            {
                if (path is not null)
                {
                    return Fail($"Only one image may be given; got '{path}' and '{arg}'.");
                }

                path = arg;
                continue;
            }

            if (i + 1 >= args.Count)
            {
                return Fail($"{arg} needs a value.");
            }

            var value = args[++i];
            switch (arg)
            {
                case "--pixel-size" when Number(value) is >= DetectPixelGrid.MinSize and <= DetectPixelGrid.MaxSize and var size:
                    options = options with { PixelSize = size };
                    break;
                case "--offset" when value.Split(',') is [var x, var y] && Number(x) is >= 0 and var ox && Number(y) is >= 0 and var oy:
                    options = options with { OffsetX = ox, OffsetY = oy };
                    break;
                case "--colors" when value == "auto":
                    options = options with { Colors = null };
                    break;
                case "--colors" when int.TryParse(
                    s: value,
                    NumberStyles.None,
                    provider: CultureInfo.InvariantCulture,
                    result: out var colors
                ) && colors <= MaxColors:
                    options = options with { Colors = colors };
                    break;
                case "--tolerance" when Number(value) is >= 0 and <= 255 and var tolerance:
                    options = options with { Tolerance = tolerance };
                    break;
                case "--alpha-threshold" when byte.TryParse(
                    s: value,
                    NumberStyles.None,
                    provider: CultureInfo.InvariantCulture,
                    result: out var threshold
                ):
                    options = options with { AlphaThreshold = threshold };
                    break;
                case "--pixel-size" or "--offset" or "--colors" or "--tolerance" or "--alpha-threshold":
                    return Fail($"Bad value for {arg}: '{value}'.");
                default:
                    return Fail($"Unknown option {arg}.");
            }
        }

        return path is null ? Fail("No image given.") : new ParsedArguments(
            Options: options with { InputPath = path },
            Error: null
        );
    }

    private static double? Number(string text) =>
        double.TryParse(
            s: text,
            NumberStyles.Float,
            provider: CultureInfo.InvariantCulture,
            result: out var value
        ) && double.IsFinite(value)
            ? value
            : null;

    private static ParsedArguments Fail(string error) => new(Options: null, error);
}
