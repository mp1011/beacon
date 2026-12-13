namespace Beacon.Web.Models.Rendering;

/// <summary>The render textures drawn to before being scaled to the window: the world's and the HUD's.</summary>
public sealed class VirtualScreen
{
    public RenderTexture2D Target { get; set; }

    public RenderTexture2D HudTarget { get; set; }
}
