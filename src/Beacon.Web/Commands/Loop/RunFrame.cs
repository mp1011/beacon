namespace Beacon.Web.Commands.Loop;

/// <summary>One browser animation frame: read input, warp if asked, run the due simulation steps, draw.</summary>
public sealed class RunFrame(
    ReadKeyboardInput readKeyboardInput,
    WarpToRequestedLevel warpToRequestedLevel,
    RunDueSteps runDueSteps,
    DrawFrame drawFrame)
{
    public void Execute(double elapsedSeconds)
    {
        readKeyboardInput.Execute();
        warpToRequestedLevel.Execute();
        runDueSteps.Execute(elapsedSeconds);
        drawFrame.Execute();
    }
}
