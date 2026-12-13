namespace Beacon.Core.Tests.Commands.Simulation;

public class StompStepTests : StepSimulationFixture
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void APlayerDroppedOnTheOrcWhileSteeringIntoItLandsClearOfIt(bool jumpHeld)
    {
        var orc = _provider.GetRequiredService<Orc>();
        orc.BoxLeft = 140;
        orc.BoxTop = FloorTop - orc.Height;
        _player.BoxLeft = orc.BoxLeft;
        _player.BoxTop = orc.BoxTop - _player.Height - TileMap.TileSize;
        _input.LeftHeld = true;
        _input.JumpHeld = jumpHeld;

        for (var i = 0; i < 200 && _player.BoxBottom != FloorTop; i++)
        {
            Step();
        }

        Assert.Equal(expected: FloorTop, actual: _player.BoxBottom);
        Assert.True(_player.BoxRight <= orc.BoxLeft || _player.BoxLeft >= orc.BoxRight);
        Assert.Equal(expected: orc.MaxHealth - Player.StompDamage, actual: orc.Health);
    }

    [Fact]
    public void AWallBehindThePlayerDoesNotKeepThemBouncingOnTheOrc()
    {
        for (var y = 0; y < 10; y++)
        {
            Solid(x: 0, y);
        }

        var orc = _provider.GetRequiredService<Orc>();
        orc.BoxLeft = TileMap.TileSize + _player.Width;
        orc.BoxTop = FloorTop - orc.Height;
        _player.BoxLeft = orc.BoxLeft - 4;
        _player.BoxTop = orc.BoxTop - _player.Height - TileMap.TileSize;

        for (var i = 0; i < 200 && _player.BoxBottom != FloorTop; i++)
        {
            Step();
        }

        Assert.Equal(expected: FloorTop, actual: _player.BoxBottom);
        Assert.True(_player.BoxRight <= orc.BoxLeft || _player.BoxLeft >= orc.BoxRight);
    }
}
