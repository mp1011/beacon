namespace Beacon.Web.Tests.Commands.Rendering;

public class ListHitboxViewBoxesTests
{
    private static readonly SpriteFrame Frame = new(
        new PixelRect(0, 0, 32, 48),
        new PixelRect(10, 24, 12, 24),
        new PixelPoint(16, 48)) { SecondaryHitbox = new PixelRect(24, 20, 6, 8) };

    private readonly DiagnosticsState _diagnostics = new() { ShowHitboxes = true };
    private readonly Player _player = new() { Position = { X = 100, Y = 50 } };
    private readonly Orc _orc = new() { Position = { X = 200, Y = 50 } };
    private readonly ActorSprite _sprite = new() { Animation = "attack" };

    private IReadOnlyList<(PixelRect Box, Color Color)> List(SpriteFrame frame)
    {
        var animations = new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { ["attack"] = [[frame]] };
        _sprite.Sheets = [new SpriteSheet(animations)];
        return new ListHitboxViewBoxes(_diagnostics, _player, _orc, _sprite, new PlaceSecondaryHitbox(new PlaceSpriteFrame())).Execute();
    }

    [Fact]
    public void TheSecondaryHitboxIsListedInRedAfterTheBodysBox()
    {
        var boxes = List(Frame);

        Assert.Equal([new PixelRect(94, 26, 12, 24), new PixelRect(190, 12, 20, 38), new PixelRect(108, 22, 6, 8)], boxes.Select(b => b.Box));
        Assert.Equal([new Color(255, 0, 255, 96), new Color(255, 0, 255, 96), new Color(255, 0, 0, 96)], boxes.Select(b => b.Color));
    }

    [Fact]
    public void AFrameWithoutASecondaryHitboxListsOnlyTheBodyBoxes() =>
        Assert.Equal([new PixelRect(94, 26, 12, 24), new PixelRect(190, 12, 20, 38)], List(Frame with { SecondaryHitbox = null }).Select(b => b.Box));

    [Theory]
    [InlineData(true, null, 86)]
    [InlineData(false, null, 108)]
    [InlineData(true, false, 108)]
    public void ItIsMirroredAsTheSpriteIs(bool facingLeft, bool? mirrorOverride, int left)
    {
        _player.FacingLeft = facingLeft;
        _sprite.MirrorOverride = mirrorOverride;

        Assert.Equal(left, List(Frame)[2].Box.X);
    }

    [Fact]
    public void NothingIsListedWhileTheViewIsOff()
    {
        _diagnostics.ShowHitboxes = false;

        Assert.Empty(List(Frame));
    }

    [Fact]
    public void WithNoSheetOnlyTheBodyBoxesAreListed() =>
        Assert.Equal(2, new ListHitboxViewBoxes(_diagnostics, _player, _orc, new ActorSprite(), new PlaceSecondaryHitbox(new PlaceSpriteFrame())).Execute().Count);
}
