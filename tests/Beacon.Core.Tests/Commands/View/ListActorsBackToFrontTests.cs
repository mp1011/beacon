namespace Beacon.Core.Tests.Commands.View;

public class ListActorsBackToFrontTests
{
    private readonly Player _player = new();
    private readonly Orc _orc = new();
    private readonly JawBat _jawBat = new();

    private static EnemyRoster RosterOf(JawBat jawBat, params Orc[] orcs)
    {
        var roster = TestRosters.Of(orcs);
        roster.JawBats.Add(jawBat);
        return roster;
    }

    [Fact]
    public void LivingEnemiesAreDrawnBehindThePlayer()
    {
        var actors = new ListActorsBackToFront(_player, RosterOf(_jawBat, _orc)).Execute();

        Assert.Equal(expected: new IBounded[] { _orc, _jawBat, _player }, actual: actors);
    }

    [Fact]
    public void ADefeatedEnemyIsDrawnOverThePlayer()
    {
        _orc.Health = 0;

        var actors = new ListActorsBackToFront(_player, RosterOf(_jawBat, _orc)).Execute();

        Assert.Equal(expected: new IBounded[] { _jawBat, _player, _orc }, actual: actors);
    }

    [Fact]
    public void EveryLivingOrcIsBehindThePlayerAndEveryDeadOneOverIt()
    {
        var (a, b, c) = (new Orc(), new Orc { Health = 0 }, new Orc());

        var actors = new ListActorsBackToFront(_player, RosterOf(_jawBat, a, b, c)).Execute();

        Assert.Equal(expected: new IBounded[] { a, c, _jawBat, _player, b }, actual: actors);
    }

    [Fact]
    public void ADeadJawBatIsDrawnOverThePlayerBehindNoLivingOrc()
    {
        _jawBat.Health = 0;

        var actors = new ListActorsBackToFront(_player, RosterOf(_jawBat, _orc)).Execute();

        Assert.Equal(expected: new IBounded[] { _orc, _player, _jawBat }, actual: actors);
    }
}
