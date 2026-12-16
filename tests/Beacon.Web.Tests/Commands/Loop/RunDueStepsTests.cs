namespace Beacon.Web.Tests.Commands.Loop;

public class RunDueStepsTests
{
    [Fact]
    public void RunsOneSimulationStepForEachDueStep()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        provider.GetRequiredService<LoadEnemyTypes>().Execute();
        var roster = provider.GetRequiredService<EnemyRoster>();
        var template = provider.GetRequiredService<EnemyTemplates>().Find("orc");
        template.Spawn(
            roster: roster,
            tile: new TileCoordinate(X: 0, Y: 0),
            placeOnTile: new Beacon.Core.Commands.Level.PlaceOnTile()
        );
        var orc = roster.Orcs.Single();

        provider.GetRequiredService<RunDueSteps>().Execute(2.5 / 60);

        // Each step shows the orc's idle frame for one more step.
        Assert.Equal(expected: 2, actual: orc.Sprite.StepsOnFrame);
    }
}
