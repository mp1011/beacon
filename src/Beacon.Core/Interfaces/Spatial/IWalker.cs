namespace Beacon.Core.Interfaces.Spatial;

/// <summary>A moving object that walks left and right at its own speed.</summary>
public interface IWalker : IMovable
{
    /// <summary>Subpixels per fixed step.</summary>
    int WalkSpeed { get; }
}

public static class WalkerExtensions
{
    /// <summary>Sets the horizontal velocity: -1 walks left, 1 right and 0 stands still.</summary>
    public static void Walk(this IWalker walker, int direction) =>
        walker.Velocity.X = direction * walker.WalkSpeed;
}
