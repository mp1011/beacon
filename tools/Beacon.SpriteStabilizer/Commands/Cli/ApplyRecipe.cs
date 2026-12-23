namespace Beacon.SpriteStabilizer.Commands.Cli;

/// <summary>
/// Rebuilds an animation from its recipe into the sheet, draws the comparison and reports what to look at. The recipe is
/// read and the frames are made before anything is written.
/// </summary>
public sealed class ApplyRecipe(
    LoadAnimation loadAnimation,
    RebuildFromRecipe rebuildFromRecipe,
    WriteStabilizedOutputs writeStabilizedOutputs,
    FormatApplyReport formatApplyReport)
{
    public void Execute(StabilizerOptions options, TextWriter output)
    {
        var loaded = loadAnimation.Execute(options.SheetPath, options.Animation);
        var rebuilt = rebuildFromRecipe.Execute(loaded)
            ?? throw new FormatException($"There is no recipe for '{options.Animation}' in {loaded.Files.Recipe}.");
        var outputs = writeStabilizedOutputs.Execute(loaded, rebuilt, options);
        output.Write(formatApplyReport.Execute(loaded, rebuilt, outputs));
    }
}
