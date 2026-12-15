namespace Beacon.Core.Tests.Commands.Behavior;

public class IsJawBatBiteOverTests
{
    private readonly Player _player = new();
    private readonly JawBat _jawBat = new();

    public IsJawBatBiteOverTests()
    {
        _jawBat.Position.X = 10 * TileMap.TileSize;
    }

    [Fact]
    public void GoesOnWhileItHasTouchedNothing()
    {
        _jawBat.Sprite.Frame = JawBat.BiteHoldFrame;

        Assert.False(Over());
    }

    [Fact]
    public void EndsOnceItHasHurtThePlayer()
    {
        _jawBat.AttackHitRegistered = true;

        Assert.True(Over());
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(JawBat.BiteHoldFrame, true)]
    public void EndsOnRunningIntoThePlayerOnlyOnceItsJawsAreOpen(int frame, bool over)
    {
        _jawBat.Position.X = _player.Position.X;
        _jawBat.Position.Y = _player.BoxTop;
        _jawBat.Sprite.Frame = frame;

        Assert.Equal(expected: over, actual: Over());
    }

    private bool Over() => new IsJawBatBiteOver(_player).Execute(_jawBat);
}
