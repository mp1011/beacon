namespace Beacon.Web.Commands.Rendering;

/// <summary>Loads the virtual screen's render textures, the world's and the HUD's. Needs the window to be open.</summary>
public sealed class CreateVirtualScreen(VirtualScreen virtualScreen)
{
    public void Execute()
    {
        virtualScreen.Target = Load(width: Camera.ViewWidth, height: Camera.ViewHeight);
        virtualScreen.HudTarget = Load(width: ScreenLayout.Width, height: ScreenLayout.HudHeight);
    }

    private static RenderTexture2D Load(int width, int height)
    {
        var target = Raylib.LoadRenderTexture(width, height);
        Raylib.SetTextureFilter(target.Texture, TextureFilter.Point);
        return target;
    }
}
