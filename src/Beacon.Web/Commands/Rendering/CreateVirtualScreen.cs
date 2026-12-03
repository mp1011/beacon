using Beacon.Core.Models.View;
using Beacon.Web.Models.Rendering;
using Raylib_cs;

namespace Beacon.Web.Commands.Rendering;

/// <summary>Loads the virtual screen's render texture. Needs the window to be open.</summary>
public sealed class CreateVirtualScreen(VirtualScreen virtualScreen)
{
    public void Execute()
    {
        virtualScreen.Target = Raylib.LoadRenderTexture(Camera.ViewWidth, Camera.ViewHeight);
        Raylib.SetTextureFilter(virtualScreen.Target.Texture, TextureFilter.Point);
    }
}
