namespace Beacon.Core.Tests.Interfaces.Animation;

public class MultiPartExtensionsTests
{
    private sealed class Body(params SpritePart[] parts) : IMultiPart
    {
        public IntVector Position { get; } = new();

        public IReadOnlyList<SpritePart> Parts { get; } = parts;
    }

    /// <summary>A part showing a frame whose hitbox stands on its origin, under its middle.</summary>
    private static SpritePart Part(int width, int height, PixelPoint offset = default)
    {
        var part = new SpritePart(PlayerAnimations.Idle, offset);
        part.Sprite.Wear(TestSpriteSheets.Boxed(width, height));
        return part;
    }

    [Fact]
    public void ThePartsBoxEnclosesEveryPartsHitboxAtItsOffset()
    {
        var body = new Body(
            Part(width: 40, height: 10),
            Part(width: 10, height: 30, offset: new PixelPoint(X: 18, Y: -8))
        );

        // The first spans (-20,-10) to (20,0), the second (13,-38) to (23,-8).
        Assert.Equal(expected: new PixelRect(X: -20, Y: -38, Width: 43, Height: 38), actual: body.PartsBox);
    }

    [Fact]
    public void APartWithNothingToShowDoesNotStretchTheBox()
    {
        var hidden = new SpritePart(PlayerAnimations.Idle, offset: new PixelPoint(X: 500, Y: 500));

        var body = new Body(Part(width: 10, height: 20), hidden);

        Assert.Equal(expected: new PixelRect(X: -5, Y: -20, Width: 10, Height: 20), actual: body.PartsBox);
    }

    [Fact]
    public void WithNothingToShowTheBoxIsEmpty() =>
        Assert.Equal(expected: default, actual: new Body(new SpritePart(PlayerAnimations.Idle)).PartsBox);
}
