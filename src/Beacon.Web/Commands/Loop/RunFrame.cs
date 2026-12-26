namespace Beacon.Web.Commands.Loop;

/// <summary>
/// One browser animation frame: read input, warp if asked, load a fetched world, run the due simulation steps, draw.
/// </summary>
[ExceedsDependencyLimit("Each stage of a frame is its own command, run in a fixed order.")]
public sealed class RunFrame(
    ReadKeyboardInput readKeyboardInput,
    WarpToRequestedLevel warpToRequestedLevel,
    ApplyWorldReload applyWorldReload,
    LoadSpriteTextures loadSpriteTextures,
    RunDueSteps runDueSteps,
    DrawFrame drawFrame)
{
    public void Execute(double elapsedSeconds)
    {
        readKeyboardInput.Execute();
        warpToRequestedLevel.Execute();
        if (applyWorldReload.Execute())
        {
            // The new map may use tile sheets the old one did not.
            loadSpriteTextures.Execute();
        }

        runDueSteps.Execute(elapsedSeconds);
        drawFrame.Execute();
    }
}
