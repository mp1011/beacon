namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>The label of a mode in the Mode menu.</summary>
public sealed class NameEditorMode
{
    public string Execute(EditorMode mode) => mode switch
    {
        EditorMode.ObjectPlacement => "Object Placement",
        EditorMode.ViewLightLevels => "View Light Levels",
        _ => mode.ToString(),
    };
}
