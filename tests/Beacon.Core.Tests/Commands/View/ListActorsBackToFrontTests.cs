namespace Beacon.Core.Tests.Commands.View;

public class ListActorsBackToFrontTests
{
    private readonly Player _player = new();
    private readonly Orc _orc = new();
    private readonly JawBat _jawBat = new();

    [Fact]
    public void LivingEnemiesAreDrawnBehindThePlayer()
    {
        var actors = new ListActorsBackToFront(_player, _orc, _jawBat).Execute();

        Assert.Equal(expected: new IBounded[] { _orc, _jawBat, _player }, actual: actors);
    }

    [Fact]
    public void ADefeatedEnemyIsDrawnOverThePlayer()
    {
        _orc.Health = 0;

        var actors = new ListActorsBackToFront(_player, _orc, _jawBat).Execute();

        Assert.Equal(expected: new IBounded[] { _jawBat, _player, _orc }, actual: actors);
    }
}
