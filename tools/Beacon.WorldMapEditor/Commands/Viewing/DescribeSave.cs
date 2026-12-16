namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>The status message after a save.</summary>
public sealed class DescribeSave
{
    public string Execute(int written, int removed) =>
        $"Saved: {written} region {(written == 1 ? "file" : "files")} written, {removed} removed.";
}
