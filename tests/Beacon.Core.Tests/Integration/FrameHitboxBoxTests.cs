namespace Beacon.Core.Tests.Integration;

/// <summary>An actor's box is the hitbox of the frame its sprite shows.</summary>
public class FrameHitboxBoxTests
{
    private static readonly SpriteFrame First = new(
        Region: new PixelRect(X: 0, Y: 0, Width: 32, Height: 48),
        Hitbox: new PixelRect(X: 10, Y: 22, Width: 12, Height: 24),
        Origin: new PixelPoint(X: 16, Y: 48)
    );

    private static readonly SpriteFrame Second =
        First with { Hitbox = new PixelRect(X: 4, Y: 30, Width: 20, Height: 18) };

    private static readonly PixelRect FirstBox = new(X: 94, Y: 24, Width: 12, Height: 24);
    private static readonly PixelRect SecondBox = new(X: 88, Y: 32, Width: 20, Height: 18);

    private static void TwoFrames(ActorSprite sprite, string animation)
    {
        sprite.Sheets = [TestSpriteSheets.Of(animation, First, Second)];
        sprite.Animation = animation;
    }

    private static PixelRect Box(IBounded body) => new(X: body.BoxLeft, Y: body.BoxTop, body.Width, body.Height);

    private static void AssertEachFramesBox(IBounded body, ActorSprite sprite)
    {
        Assert.Equal(expected: FirstBox, actual: Box(body));

        sprite.Frame = 1;

        Assert.Equal(expected: SecondBox, actual: Box(body));
    }

    [Fact]
    public void ThePlayersBoxIsTheShownFramesHitbox()
    {
        var player = new Player { Position = { X = 100, Y = 50 } };
        TwoFrames(player.Sprite, PlayerAnimations.Idle);

        AssertEachFramesBox(body: player, player.Sprite);
    }

    [Fact]
    public void AnOrcsBoxIsTheShownFramesHitbox()
    {
        var orc = new Orc { Position = { X = 100, Y = 50 } };
        TwoFrames(orc.Sprite, EnemyAnimations.Idle);

        AssertEachFramesBox(body: orc, orc.Sprite);
    }

    [Fact]
    public void AJawBatsBoxIsTheShownFramesHitbox()
    {
        var jawBat = new JawBat { Position = { X = 100, Y = 50 } };
        TwoFrames(jawBat.Sprite, EnemyAnimations.Flying);

        AssertEachFramesBox(body: jawBat, jawBat.Sprite);
    }

    [Fact]
    public void ABeaconShowingOnlyItsBaseHasTheShownFramesHitbox()
    {
        var beacon = new LevelBeacon(new TileCoordinate(X: 0, Y: 0), active: true) { Position = { X = 100, Y = 50 } };
        TwoFrames(beacon.Base.Sprite, BeaconAnimations.Base);

        AssertEachFramesBox(body: beacon, beacon.Base.Sprite);
    }

    [Theory]
    [InlineData(false, null, 94)]
    [InlineData(true, null, 94)]
    [InlineData(true, false, 94)]
    public void ACentredHitboxStaysPutHoweverItIsMirrored(bool facingLeft, bool? mirrorOverride, int left)
    {
        var player = new Player { Position = { X = 100, Y = 50 }, FacingLeft = facingLeft };
        TwoFrames(player.Sprite, PlayerAnimations.Idle);
        player.Sprite.MirrorOverride = mirrorOverride;

        Assert.Equal(expected: left, actual: player.BoxLeft);
    }

    // The box reaches 4 px left of the position and 8 px right of it.
    [Theory]
    [InlineData(false, null, 96)]
    [InlineData(true, null, 92)]
    [InlineData(true, false, 96)]
    [InlineData(false, true, 92)]
    public void AnOffCentreHitboxIsMirroredAsTheArtIs(bool facingLeft, bool? mirrorOverride, int left)
    {
        var frame = TestSpriteSheets.Boxed(width: 12, height: 24, offsetX: -4);
        var player = new Player { Position = { X = 100, Y = 50 }, FacingLeft = facingLeft };
        var orc = new Orc { Position = { X = 100, Y = 50 }, FacingLeft = facingLeft };
        foreach (var sprite in new[] { player.Sprite, orc.Sprite })
        {
            sprite.Wear(frame);
            sprite.MirrorOverride = mirrorOverride;
        }

        Assert.Equal(expected: left, actual: player.BoxLeft);
        Assert.Equal(expected: left, actual: orc.BoxLeft);
    }

    [Fact]
    public void WithNoFrameToShowTheBoxIsTheDefault()
    {
        var bare = new Orc();
        var lacking = new Orc();
        lacking.Sprite.Wear(TestSpriteSheets.Boxed(width: 2, height: 2));
        lacking.Sprite.Animation = EnemyAnimations.Attack;

        Assert.Equal(
            expected: (bare.Width, bare.Height, bare.BoxOffset),
            actual: (lacking.Width, lacking.Height, lacking.BoxOffset)
        );
        Assert.True(bare.Width > 2);
    }
}
