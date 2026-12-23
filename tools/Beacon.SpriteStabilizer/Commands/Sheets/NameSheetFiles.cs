namespace Beacon.SpriteStabilizer.Commands.Sheets;

/// <summary>
/// The files that go with a sheet, from its image or its JSON: <c>orc.pixels.png</c> has <c>orc.pixels.json</c>,
/// <c>orc.pixels.original.png</c> and <c>orc.pixels.stabilize.json</c>. The last two do not match the
/// <c>*.pixels.png</c> and <c>*.pixels.json</c> patterns the web build embeds.
/// </summary>
public sealed class NameSheetFiles
{
    public SheetFiles Execute(string sheetPath) => new(
        Image: Path.ChangeExtension(sheetPath, extension: ".png"),
        Json: Path.ChangeExtension(sheetPath, extension: ".json"),
        Original: Path.ChangeExtension(sheetPath, extension: ".original.png"),
        Recipe: Path.ChangeExtension(sheetPath, extension: ".stabilize.json")
    );
}
