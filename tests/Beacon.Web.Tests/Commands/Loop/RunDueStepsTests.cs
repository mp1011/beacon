namespace Beacon.Web.Tests.Commands.Loop;

public class RunDueStepsTests
{
    [Fact]
    public void RunsOneSimulationStepForEachDueStep()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        provider.GetRequiredService<LoadOrcSprite>().Execute();
        var orc = provider.GetRequiredService<Orc>();

        provider.GetRequiredService<RunDueSteps>().Execute(2.5 / 60);

        // Each step shows the orc's idle frame for one more step.
        Assert.Equal(expected: 2, actual: orc.Sprite.StepsOnFrame);
    }
}
