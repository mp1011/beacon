namespace Beacon.WorldMapEditor.Models.Editing;

/// <summary>What was typed into a setting that could not be applied, and why.</summary>
public sealed record RejectedEdit(string Text, string Error);
