namespace Beacon.SpriteStabilizer.Commands.Cli;

/// <summary>
/// Reports, for the sheet as it is now, how far each part is from being the same pixels in every frame, and the frames
/// that are the same shape a pixel or two apart.
/// </summary>
public sealed class CheckAnimation(
    LoadAnimation loadAnimation,
    RebuildFromRecipe rebuildFromRecipe,
    FormatPartReport formatPartReport,
    FormatOutlineReport formatOutlineReport)
{
    public void Execute(StabilizerOptions options, TextWriter output)
    {
        var loaded = loadAnimation.Execute(options.SheetPath, options.Animation);
        var rebuilt = rebuildFromRecipe.Execute(loaded);

        output.WriteLine($"Checked {loaded.Files.Image}");
        output.Write(rebuilt is null
            ? $"Parts: not compared, there is no recipe for '{options.Animation}'.{Environment.NewLine}"
            : formatPartReport.Execute(loaded, rebuilt));
        output.Write(formatOutlineReport.Execute(loaded));
    }
}
