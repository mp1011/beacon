namespace Beacon.Core.Tests.Commands.Movement;

public class LaunchJumpTests
{
    private const int Subpixels = IMovable.SubpixelsPerPixel;

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(32)]
    [InlineData(52)]
    [InlineData(80)]
    [InlineData(100)]
    public void PeaksAtExactlyTheJumpHeightAndNoSlowerLaunchDoes(int jumpHeight)
    {
        var body = new Jumper(jumpHeight);
        new LaunchJump().Execute(body);
        var speed = -body.Velocity.Y;

        Assert.True(
            condition: RiseFromRest(speed) >= jumpHeight * Subpixels,
            userMessage: "the launch reaches the full height"
        );
        Assert.True(
            condition: RiseFromRest(speed - 1) < jumpHeight * Subpixels,
            userMessage: "a launch one speed unit slower falls short"
        );
    }

    [Theory]
    [InlineData(10)]
    [InlineData(52)]
    public void ThePeakIsTheJumpHeightInPixels(int jumpHeight)
    {
        var body = new Jumper(jumpHeight);
        new LaunchJump().Execute(body);

        Assert.Equal(expected: jumpHeight, actual: (RiseFromRest(-body.Velocity.Y) + Subpixels / 2) / Subpixels);
    }

    /// <summary>The highest point, in subpixels above the start, of a body launched at this speed under gravity.</summary>
    private static int RiseFromRest(int speed)
    {
        var body = new Jumper(0);
        body.Velocity.Y = -speed;
        var gravity = new ApplyGravity();
        var peak = 0;

        while (body.Velocity.Y < 0)
        {
            gravity.Execute(body);
            body.AddSubpixels(amountX: 0, amountY: body.Velocity.Y);
            peak = Math.Max(peak, -(body.Position.Y * Subpixels + body.Subpixel.Y));
        }

        return peak;
    }

    private sealed class Jumper(int jumpHeight) : IJumper
    {
        public int JumpHeight => jumpHeight;
        public int Width => 1;
        public int Height => 1;
        public PixelPoint BoxOffset => new(X: 0, Y: 0);
        public IntVector Position { get; } = new();
        public Motion Motion { get; } = new();
        public Collision Collision { get; } = new();
    }
}
