using Raylib_cs;

namespace Beacon.Web.Models.Rendering;

/// <summary>The view-sized render texture the world is drawn to before being scaled to the window.</summary>
public sealed class VirtualScreen
{
    public RenderTexture2D Target { get; set; }
}
