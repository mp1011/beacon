namespace Beacon.SpriteStabilizer.Commands.Cli;

/// <summary>Writes everything <c>apply</c> makes: the sheet, its untouched copy the first time, and the comparison.</summary>
public sealed class WriteStabilizedOutputs(SaveStabilizedSheet saveStabilizedSheet, WriteComparison writeComparison)
{
    public StabilizedOutputs Execute(LoadedAnimation loaded, RebuiltAnimation rebuilt, StabilizerOptions options)
    {
        var images = rebuilt.Frames.Select(frame => frame.Image).ToList();
        var pasted = saveStabilizedSheet.Execute(loaded, images);
        var (still, moving) = writeComparison.Execute(loaded, stabilized: images, options.OutputFolder, options.Scale);
        return new StabilizedOutputs(still, moving, pasted.Conflicts);
    }
}
