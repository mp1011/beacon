namespace Beacon.Web.Tests.Commands.Rendering;

public class ListHitboxViewBoxesTests
{
    private static readonly SpriteFrame Frame = new(
        Region: new PixelRect(X: 0, Y: 0, Width: 32, Height: 48),
        Hitbox: new PixelRect(X: 10, Y: 24, Width: 12, Height: 24),
        Origin: new PixelPoint(X: 16, Y: 48)
    ) { DamageHitbox = new PixelRect(X: 24, Y: 20, Width: 6, Height: 8) };

    private readonly DiagnosticsState _diagnostics = new() { ShowHitboxes = true };
    private readonly Player _player = new() { Position = { X = 100, Y = 50 } };
    private readonly Orc _orc = new() { Position = { X = 200, Y = 50 } };
    private readonly JawBat _jawBat = new() { Position = { X = 300, Y = 50 } };
    private readonly ActorSprite _sprite;

    public ListHitboxViewBoxesTests()
    {
        _sprite = _player.Sprite;
        _sprite.Animation = "attack";
    }

    private EnemyRoster Roster(Orc orc)
    {
        var roster = new EnemyRoster();
        roster.Orcs.Add(orc);
        roster.JawBats.Add(_jawBat);
        return roster;
    }

    private IReadOnlyList<(PixelRect Box, Color Color)> List(SpriteFrame frame)
    {
        var animations = new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { ["attack"] = [[frame]] };
        _sprite.Sheets = [new SpriteSheet(animations)];
        return new ListHitboxViewBoxes(
            _diagnostics,
            _player,
            Roster(_orc),
            _sprite,
            new PlaceFrameHitbox(new PlaceSpriteFrame())
        ).Execute();
    }

    [Fact]
    public void TheDamageHitboxIsListedInRedAfterTheBodysBox()
    {
        var boxes = List(Frame);

        Assert.Equal(
            expected: [
                new PixelRect(X: 94, Y: 26, Width: 12, Height: 24),
                new PixelRect(X: 190, Y: 12, Width: 20, Height: 38),
                new PixelRect(X: 294, Y: 44, Width: 12, Height: 12),
                new PixelRect(X: 108, Y: 22, Width: 6, Height: 8)
            ],
            actual: boxes.Select(b => b.Box)
        );
        Assert.Equal(
            expected: [
                new Color(r: 255, g: 0, b: 255, a: 96),
                new Color(r: 255, g: 0, b: 255, a: 96),
                new Color(r: 255, g: 0, b: 255, a: 96),
                new Color(r: 255, g: 0, b: 0, a: 96)
            ],
            actual: boxes.Select(b => b.Color)
        );
    }

    [Fact]
    public void AFrameWithoutADamageHitboxListsOnlyTheBodyBoxes() =>
        Assert.Equal(
            expected: [
                new PixelRect(X: 94, Y: 26, Width: 12, Height: 24),
                new PixelRect(X: 190, Y: 12, Width: 20, Height: 38),
                new PixelRect(X: 294, Y: 44, Width: 12, Height: 12)
            ],
            actual: List(Frame with { DamageHitbox = null }).Select(b => b.Box)
        );

    [Fact]
    public void TheWeakspotHitboxIsListedInGreenAfterTheDamageHitbox()
    {
        var boxes = List(Frame with { WeakspotHitbox = new PixelRect(X: 12, Y: 10, Width: 8, Height: 6) });

        Assert.Equal(expected: new PixelRect(X: 96, Y: 12, Width: 8, Height: 6), actual: boxes[4].Box);
        Assert.Equal(expected: new Color(r: 0, g: 255, b: 0, a: 96), actual: boxes[4].Color);
        Assert.Equal(expected: 5, actual: boxes.Count);
    }

    [Fact]
    public void TheOrcsWeakspotHitboxIsListedToo()
    {
        var frame = Frame with
        {
            DamageHitbox = null,
            WeakspotHitbox = new PixelRect(X: 12, Y: 10, Width: 8, Height: 6),
        };
        _orc.Sprite.Animation = "attack";
        _orc.Sprite.Sheets = [new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
        {
            ["attack"] = [[frame]],
        })];

        var boxes = List(Frame with { DamageHitbox = null });

        Assert.Equal(expected: new PixelRect(X: 196, Y: 12, Width: 8, Height: 6), actual: boxes[3].Box);
        Assert.Equal(expected: new Color(r: 0, g: 255, b: 0, a: 96), actual: boxes[3].Color);
        Assert.Equal(expected: 4, actual: boxes.Count);
    }

    [Theory]
    [InlineData(true, null, 86)]
    [InlineData(false, null, 108)]
    [InlineData(true, false, 108)]
    public void ItIsMirroredAsTheSpriteIs(bool facingLeft, bool? mirrorOverride, int left)
    {
        _player.FacingLeft = facingLeft;
        _sprite.MirrorOverride = mirrorOverride;

        Assert.Equal(expected: left, actual: List(Frame)[3].Box.X);
    }

    [Fact]
    public void TheJawBatsFrameHitboxesAreListedToo()
    {
        _jawBat.Sprite.Animation = "attack";
        _jawBat.Sprite.Sheets = [new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
        {
            ["attack"] = [[Frame]],
        })];

        var boxes = List(Frame with { DamageHitbox = null });

        Assert.Equal(expected: new PixelRect(X: 308, Y: 22, Width: 6, Height: 8), actual: boxes[3].Box);
        Assert.Equal(expected: 4, actual: boxes.Count);
    }

    [Fact]
    public void TheBodyBoxIsTheShownFramesHitbox()
    {
        var boxes = List(Frame with { Hitbox = new PixelRect(X: 6, Y: 18, Width: 20, Height: 30) });

        Assert.Equal(expected: new PixelRect(X: 90, Y: 20, Width: 20, Height: 30), actual: boxes[0].Box);
    }

    [Fact]
    public void NothingIsListedWhileTheViewIsOff()
    {
        _diagnostics.ShowHitboxes = false;

        Assert.Empty(List(Frame));
    }

    [Fact]
    public void WithNoSheetOnlyTheBodyBoxesAreListed() =>
        Assert.Equal(
            expected: 3,
            actual: new ListHitboxViewBoxes(
                _diagnostics,
                _player,
                Roster(_orc),
                    new ActorSprite(),
                new PlaceFrameHitbox(new PlaceSpriteFrame())
            ).Execute().Count
        );

    [Fact]
    public void AScittertoothsBodyAndWeakspotAreListedToo()
    {
        var scittertooth = new Scittertooth { Position = { X = 400, Y = 50 } };
        var weakspot = new PixelRect(X: 20, Y: 24, Width: 4, Height: 4);
        var frame = Frame with { DamageHitbox = null, WeakspotHitbox = weakspot };
        scittertooth.Sprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { ["idle"] = [[frame]] }),
        ];
        scittertooth.Sprite.Animation = "idle";
        var roster = Roster(_orc);
        roster.Scittertooths.Add(scittertooth);
        var animations = new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { ["attack"] = [[Frame]] };
        _sprite.Sheets = [new SpriteSheet(animations)];

        var boxes = new ListHitboxViewBoxes(
            _diagnostics,
            _player,
            roster,
            _sprite,
            new PlaceFrameHitbox(new PlaceSpriteFrame())
        ).Execute();

        var body = new PixelRect(X: 394, Y: 26, Width: 12, Height: 24);
        var shownWeakspot = new PixelRect(X: 404, Y: 26, Width: 4, Height: 4);
        var green = new Color(r: 0, g: 255, b: 0, a: 96);
        Assert.Contains(expected: body, collection: boxes.Select(b => b.Box));
        Assert.Contains(expected: (shownWeakspot, green), collection: boxes);
    }

    [Fact]
    public void AFireballsBodyIsListedToo()
    {
        var fireball = new Projectile { Position = { X = 500, Y = 50 } };
        fireball.Sprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { ["small_flying"] = [[Frame]] }),
        ];
        fireball.Sprite.Animation = "small_flying";
        var roster = Roster(_orc);
        roster.Projectiles.Add(fireball);
        var animations = new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { ["attack"] = [[Frame]] };
        _sprite.Sheets = [new SpriteSheet(animations)];

        var boxes = new ListHitboxViewBoxes(
            _diagnostics,
            _player,
            roster,
            _sprite,
            new PlaceFrameHitbox(new PlaceSpriteFrame())
        ).Execute();

        Assert.Contains(
            expected: (new PixelRect(X: 494, Y: 26, Width: 12, Height: 24), new Color(r: 255, g: 0, b: 255, a: 96)),
            collection: boxes
        );
    }
}
