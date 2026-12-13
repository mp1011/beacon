namespace Beacon.RegionEditor.Models.Viewing;

/// <summary>The sheet image being edited.</summary>
public sealed class SheetImage : IDisposable
{
    public Image? Image { get; set; }

    public void Dispose() => Image?.Dispose();
}
