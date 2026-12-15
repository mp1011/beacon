namespace Beacon.Web;

public static partial class Program
{
    private static RunFrame? _runFrame;

    public static void Main()
    {
        var provider = new ServiceCollection()
            .AddBeaconCore()
            .AddBeaconWeb()
            .BuildServiceProvider();

        // The sprite sets the player's box, which spawning needs.
        provider.GetRequiredService<LoadPlayerSprite>().Execute();
        provider.GetRequiredService<LoadOrcSprite>().Execute();
        provider.GetRequiredService<LoadJawBatSprite>().Execute();
        provider.GetRequiredService<LoadBeaconSprite>().Execute();
        provider.GetRequiredService<LoadOrcStats>().Execute();
        provider.GetRequiredService<LoadJawBatStats>().Execute();
        provider.GetRequiredService<LoadPlayerStats>().Execute();
        provider.GetRequiredService<LoadStaminaBands>().Execute();
        provider.GetRequiredService<LoadKnockbackSettings>().Execute();
        provider.GetRequiredService<LoadHudSheet>().Execute();
        provider.GetRequiredService<LoadLevel>().Execute(1);

        // main.js calls Resize with the real size before the first frame.
        Raylib.InitWindow(ScreenLayout.Width, ScreenLayout.Height, title: "Beacon");
        provider.GetRequiredService<CreateVirtualScreen>().Execute();
        provider.GetRequiredService<LoadSpriteTextures>().Execute();
        _runFrame = provider.GetRequiredService<RunFrame>();
    }

    /// <summary>Called by main.js from requestAnimationFrame; the browser owns the loop, so nothing here blocks.</summary>
    [JSExport]
    internal static void Frame(double elapsedSeconds) => _runFrame?.Execute(elapsedSeconds);

    /// <summary>Called by main.js with the browser window's size in device pixels.</summary>
    [JSExport]
    internal static void Resize(int width, int height)
    {
        // Emscripten's GLFW records the CSS-stretched canvas size before raylib listens for resizes, then ignores
        // a request for that same size, leaving raylib at 320x180. Asking for another size first forces the report.
        Raylib.SetWindowSize(width: width + 1, height);
        Raylib.SetWindowSize(width, height);
    }
}
