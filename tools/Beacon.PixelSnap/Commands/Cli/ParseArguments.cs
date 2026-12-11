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
          --tiles <cols>x<rows>  Tile sheet mode: snap each tile on its own and write them with no gaps. Separator
                                 lines are found and skipped; without them the image is split into equal cells.
                                 Not with --pixel-size or --offset.
          --tile-size <n>        Art pixels per tile side in tile sheet mode (1..256). Default: 16.
          --debug                Also write <name>.grid.png: the source with the grid drawn on it.
          --help                 Show this text.
        """;

    public const int MaxColors = 256;

    /// <summary>Largest tile count per axis, and largest tile size.</summary>
    public const int MaxTiles = 256;

    public ParsedArguments Execute(IReadOnlyList<string> args)
    {
        string? path = null;
        var hasTileSize = false;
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
                case "--tiles" when value.Split('x') is [var across, var down]
                    && Count(across) is { } columns && Count(down) is { } rows:
                    options = options with { Tiles = new TileCount(columns, rows) };
                    break;
                case "--tile-size" when Count(value) is { } tileSize:
                    options = options with { TileSize = tileSize };
                    hasTileSize = true;
                    break;
                case "--pixel-size" or "--offset" or "--colors" or "--tolerance" or "--alpha-threshold"
                    or "--tiles" or "--tile-size":
                    return Fail($"Bad value for {arg}: '{value}'.");
                default:
                    return Fail($"Unknown option {arg}.");
            }
        }

        if (options.Tiles is not null && (options.PixelSize is not null || options.OffsetX is not null))
        {
            return Fail("--tiles finds each tile's grid itself; drop --pixel-size and --offset.");
        }

        if (options.Tiles is null && hasTileSize)
        {
            return Fail("--tile-size needs --tiles.");
        }

        return path is null ? Fail("No image given.") : new ParsedArguments(
            Options: options with { InputPath = path },
            Error: null
        );
    }

    /// <summary>A whole number from 1 to <see cref="MaxTiles"/>, or null.</summary>
    private static int? Count(string text) =>
        int.TryParse(
            s: text,
            NumberStyles.None,
            provider: CultureInfo.InvariantCulture,
            result: out var value
        ) && value is >= 1 and <= MaxTiles
            ? value
            : null;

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
