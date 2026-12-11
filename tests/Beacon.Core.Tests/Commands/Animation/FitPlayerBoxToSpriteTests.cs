namespace Beacon.Core.Tests.Commands.Animation;

public class FitPlayerBoxToSpriteTests
{
    private readonly Player _player = new() { Position = { X = 100, Y = 50 } };
    private readonly ActorSprite _sprite = new();

    [Fact]
    public void ThePlayersBoxSitsWhereTheFirstFramesHitboxIsRelativeToItsOrigin()
    {
        _sprite.Sheets = [Sheet(new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 32, Height: 48),
            Hitbox: new PixelRect(X: 10, Y: 22, Width: 12, Height: 24),
            Origin: new PixelPoint(X: 16, Y: 48)
        ))];

        new FitPlayerBoxToSprite(_player, _sprite).Execute();

        Assert.Equal(expected: new PixelPoint(X: -6, Y: -26), actual: _player.BoxOffset);
        Assert.Equal(expected: (100, 50), actual: (_player.Position.X, _player.Position.Y));
    }

    [Fact]
    public void AnOversizedFramesOffsetIsScaledToThePlayer()
    {
        _sprite.Sheets = [Sheet(new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 64, Height: 96),
            Hitbox: new PixelRect(X: 20, Y: 44, Width: 24, Height: 48),
            Origin: new PixelPoint(X: 32, Y: 96)
        ))];

        new FitPlayerBoxToSprite(_player, _sprite).Execute();

        Assert.Equal(expected: new PixelPoint(X: -6, Y: -26), actual: _player.BoxOffset);
    }

    [Fact]
    public void TheBoxComesFromTheIdleFrameWhileAnotherAnimationPlays()
    {
        var idle = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 32, Height: 48),
            Hitbox: new PixelRect(X: 10, Y: 22, Width: 12, Height: 24),
            Origin: new PixelPoint(X: 16, Y: 48)
        );
        var walk = idle with { Hitbox = new PixelRect(X: 10, Y: 20, Width: 12, Height: 24) };
        _sprite.Sheets = [new(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
        {
            [PlayerAnimations.Idle] = [[idle]],
            [PlayerAnimations.Walk] = [[walk]],
        })];
        _sprite.Animation = PlayerAnimations.Walk;

        new FitPlayerBoxToSprite(_player, _sprite).Execute();

        Assert.Equal(expected: new PixelPoint(X: -6, Y: -26), actual: _player.BoxOffset);
    }

    [Fact]
    public void WithoutASheetTheDefaultOffsetIsKept()
    {
        new FitPlayerBoxToSprite(_player, _sprite).Execute();

        Assert.Equal(expected: Player.DefaultBoxOffset, actual: _player.BoxOffset);
    }

    private static SpriteSheet Sheet(SpriteFrame frame) =>
        new(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { [PlayerAnimations.Idle] = [[frame]] });
}
