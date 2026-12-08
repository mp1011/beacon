namespace Beacon.AnimationEditor.Models.Viewing;

/// <summary>The sprite sheet image being edited.</summary>
public sealed class SheetImage : IDisposable
{
    public Image? Image { get; set; }

    public void Dispose() => Image?.Dispose();
}
