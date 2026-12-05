namespace Beacon.Web.Models.Diagnostics;

/// <summary>Developer overlays the player has switched on.</summary>
public sealed class DiagnosticsState
{
    /// <summary>Draw the player's hitbox and position over the sprite. Toggled with Right Alt + H.</summary>
    public bool ShowHitboxes { get; set; }
}
