namespace Beacon.Web.Tests.Commands.Loop;

public class RunDueStepsTests
{
    [Fact]
    public void RunsOneSimulationStepForEachDueStep()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        var npc = provider.GetRequiredService<DummyTestNPC>();

        provider.GetRequiredService<RunDueSteps>().Execute(2.5 / 60);

        Assert.Equal(DummyTestNPC.JumpIntervalSteps - 2, npc.StepsUntilJump);
    }
}
