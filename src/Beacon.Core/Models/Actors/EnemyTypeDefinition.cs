namespace Beacon.Core.Models.Actors;

/// <summary>
/// One entry of <c>enemies.json</c>: a type of enemy, the kind of AI it uses, its content files and how a level marks it.
/// </summary>
/// <param name="Name">Unique name; spawns refer to the type by it.</param>
/// <param name="Kind">One of <see cref="EnemyKinds.All"/>.</param>
/// <param name="StatsFile">Embedded stats JSON for the kind's parser.</param>
/// <param name="SheetFile">Embedded sprite sheet JSON.</param>
/// <param name="ImageFile">Embedded sprite sheet image.</param>
/// <param name="Marker">The character that spawns it in an ASCII level.</param>
/// <param name="Colour">The 0xRRGGBB pixel that spawns it in a bitmap level.</param>
[ExceedsDependencyLimit("Plain data read from enemies.json, not dependencies.")]
public sealed record EnemyTypeDefinition(
    string Name,
    string Kind,
    string StatsFile,
    string SheetFile,
    string ImageFile,
    char Marker,
    int Colour
);
