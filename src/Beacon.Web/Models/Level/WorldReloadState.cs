namespace Beacon.Web.Models.Level;

/// <summary>Where a reload of the world from the dev server stands (Alt + M).</summary>
public sealed class WorldReloadState
{
    /// <summary>The player asked for a reload that the page has not started fetching.</summary>
    public bool Requested { get; set; }

    /// <summary>What the player had when they asked, to keep once the world arrives.</summary>
    public KeptProgress? Keep { get; set; }

    /// <summary>The page is fetching the world.</summary>
    public bool Fetching { get; set; }

    /// <summary>The fetched zip of the world's files, not loaded yet.</summary>
    public byte[]? Archive { get; set; }

    /// <summary>Why the last reload failed; null when it did not.</summary>
    public string? Error { get; set; }

    /// <summary>
    /// The files of the last world that was reloaded, by their path in <c>Content/World</c>, so that returning to the world
    /// shows it again; null while the world is the build's own.
    /// </summary>
    public IReadOnlyDictionary<string, byte[]>? Files { get; set; }
}
