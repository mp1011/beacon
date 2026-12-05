namespace Beacon.Web.Models.Diagnostics;

/// <summary>Developer overlays the player has switched on.</summary>
public sealed class DiagnosticsState
{
    /// <summary>Draw the player's hitbox and position over the sprite. Toggled with Alt + H (Right Alt, but the browser cannot tell the Alts apart).</summary>
    public bool ShowHitboxes { get; set; }
}
