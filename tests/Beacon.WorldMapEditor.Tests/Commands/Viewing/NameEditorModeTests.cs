namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class NameEditorModeTests
{
    [Theory]
    [InlineData(EditorMode.ViewLightLevels, "View Light Levels")]
    [InlineData(EditorMode.Regions, "Regions")]
    [InlineData(EditorMode.SecondaryRegions, "SecondaryRegions")]
    [InlineData(EditorMode.Tiles, "Tiles")]
    [InlineData(EditorMode.Beacons, "Beacons")]
    [InlineData(EditorMode.ObjectPlacement, "Object Placement")]
    public void NamesEachMode(EditorMode mode, string name) =>
        Assert.Equal(expected: name, actual: new NameEditorMode().Execute(mode));
}
