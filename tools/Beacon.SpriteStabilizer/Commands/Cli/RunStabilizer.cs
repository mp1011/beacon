namespace Beacon.SpriteStabilizer.Commands.Cli;

/// <summary>One run. Returns the exit code: 0, or 1 when a file or the recipe is missing or wrong.</summary>
public sealed class RunStabilizer(
    InspectAnimation inspectAnimation,
    ReportOffsets reportOffsets,
    ApplyRecipe applyRecipe,
    CheckAnimation checkAnimation)
{
    public int Execute(StabilizerOptions options, TextWriter output, TextWriter error)
    {
        try
        {
            switch (options.Command)
            {
                case StabilizerCommand.Inspect:
                    inspectAnimation.Execute(options, output);
                    break;
                case StabilizerCommand.Offsets:
                    reportOffsets.Execute(options, output);
                    break;
                case StabilizerCommand.Apply:
                    applyRecipe.Execute(options, output);
                    break;
                case StabilizerCommand.Check:
                    checkAnimation.Execute(options, output);
                    break;
            }

            return 0;
        }
        catch (Exception e) when (e is FormatException or IOException or UnauthorizedAccessException)
        {
            error.WriteLine(e.Message);
            return 1;
        }
    }
}
