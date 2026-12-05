namespace Beacon.PixelSnap.Commands.Images;

/// <summary>An output path next to the input: <c>dir/hero.png</c> with suffix <c>.pixels.png</c> is <c>dir/hero.pixels.png</c>.</summary>
public sealed class NameOutputPath
{
    public const string PixelsSuffix = ".pixels.png";
    public const string GridSuffix = ".grid.png";

    public string Execute(string inputPath, string suffix) =>
        Path.Combine(Path.GetDirectoryName(inputPath) ?? "", Path.GetFileNameWithoutExtension(inputPath) + suffix);
}
