namespace Beacon.Core.Tests.Commands.Animation;

public class FitPlayerBoxToSpriteTests
{
    private readonly Player _player = new() { Position = { X = 100, Y = 50 } };
    private readonly ActorSprite _sprite = new();

    [Fact]
    public void ThePlayersBoxSitsWhereTheFirstFramesHitboxIsRelativeToItsOrigin()
    {
        _sprite.Sheets = [Sheet(new SpriteFrame(new PixelRect(0, 0, 32, 48), new PixelRect(10, 22, 12, 24), new PixelPoint(16, 48)))];

        new FitPlayerBoxToSprite(_player, _sprite).Execute();

        Assert.Equal(new PixelPoint(-6, -26), _player.BoxOffset);
        Assert.Equal((100, 50), (_player.Position.X, _player.Position.Y));
    }

    [Fact]
    public void AnOversizedFramesOffsetIsScaledToThePlayer()
    {
        _sprite.Sheets = [Sheet(new SpriteFrame(new PixelRect(0, 0, 64, 96), new PixelRect(20, 44, 24, 48), new PixelPoint(32, 96)))];

        new FitPlayerBoxToSprite(_player, _sprite).Execute();

        Assert.Equal(new PixelPoint(-6, -26), _player.BoxOffset);
    }

    [Fact]
    public void TheBoxComesFromTheIdleFrameWhileAnotherAnimationPlays()
    {
        var idle = new SpriteFrame(new PixelRect(0, 0, 32, 48), new PixelRect(10, 22, 12, 24), new PixelPoint(16, 48));
        var walk = idle with { Hitbox = new PixelRect(10, 20, 12, 24) };
        _sprite.Sheets = [new(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
        {
            [PlayerAnimations.Idle] = [[idle]],
            [PlayerAnimations.Walk] = [[walk]],
        })];
        _sprite.Animation = PlayerAnimations.Walk;

        new FitPlayerBoxToSprite(_player, _sprite).Execute();

        Assert.Equal(new PixelPoint(-6, -26), _player.BoxOffset);
    }

    [Fact]
    public void WithoutASheetTheDefaultOffsetIsKept()
    {
        new FitPlayerBoxToSprite(_player, _sprite).Execute();

        Assert.Equal(Player.DefaultBoxOffset, _player.BoxOffset);
    }

    private static SpriteSheet Sheet(SpriteFrame frame) =>
        new(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { [PlayerAnimations.Idle] = [[frame]] });
}
