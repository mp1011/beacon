namespace Beacon.Core.Tests.Commands.Light;

public class PlanLightBakeTests
{
    private static readonly TileCoordinate Same = new(X: 1, Y: 1);
    private static readonly TileCoordinate Changed = new(X: 2, Y: 2);
    private static readonly TileCoordinate Removed = new(X: 3, Y: 3);
    private static readonly TileCoordinate Added = new(X: 4, Y: 4);

    [Fact]
    public void TracesOnlyTheChangedAndAddedBeaconsAndDropsTheRemovedOne()
    {
        var same = TestLightCaches.Beacon(Same);
        var changed = TestLightCaches.Beacon(Changed);
        byte[] newKey = [.. changed.Key.Reverse(), 0];

        var plan = new PlanLightBake().Execute(
            previous: [same, changed, TestLightCaches.Beacon(Removed)],
            current: [(Same, same.Key.ToArray()), (Changed, newKey), (Added, same.Key)]
        );

        Assert.Same(expected: same, actual: Assert.Single(plan.Reused));
        Assert.Equal(expected: [Changed, Added], actual: plan.Trace);
        Assert.Equal(expected: 1, actual: plan.Dropped);
    }
}
