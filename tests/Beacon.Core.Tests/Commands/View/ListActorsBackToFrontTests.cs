namespace Beacon.Core.Tests.Commands.View;

public class ListActorsBackToFrontTests
{
    private readonly Player _player = new();
    private readonly Orc _orc = new();

    [Fact]
    public void ADefeatedEnemyIsDrawnOverThePlayer()
    {
        _orc.Health = 0;

        var actors = new ListActorsBackToFront(_player, _orc).Execute();

        Assert.Equal(expected: new IBounded[] { _player, _orc }, actual: actors);
    }
}
