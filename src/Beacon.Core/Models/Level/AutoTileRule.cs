namespace Beacon.Core.Models.Level;

/// <summary>
/// How a tile takes part in auto tiling: the tiles of one <see cref="Group"/> can stand in for each other, and each list
/// holds the cells of the same sheet that may be placed on that side of the tile. An empty list sets no restriction.
/// </summary>
public sealed record AutoTileRule(string Group)
{
    public IReadOnlyList<int> Left { get; init; } = [];

    public IReadOnlyList<int> Top { get; init; } = [];

    public IReadOnlyList<int> Right { get; init; } = [];

    public IReadOnlyList<int> Bottom { get; init; } = [];
}
