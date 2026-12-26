namespace Beacon.Web;

public static partial class Program
{
    private static RunFrame? _runFrame;
    private static InputState? _input;
    private static WorldReloadState? _reload;

    public static void Main()
    {
        var provider = new ServiceCollection()
            .AddBeaconCore()
            .AddBeaconWeb()
            .BuildServiceProvider();

        // The sprite sets the player's box, which spawning needs.
        provider.GetRequiredService<LoadPlayerSprite>().Execute();
        provider.GetRequiredService<LoadEnemyTypes>().Execute();
        provider.GetRequiredService<LoadBeaconSprite>().Execute();
        provider.GetRequiredService<LoadPlayerStats>().Execute();
        provider.GetRequiredService<LoadDarkLevelBands>().Execute();
        provider.GetRequiredService<LoadLightSpreadTuning>().Execute();
        provider.GetRequiredService<LoadKnockbackSettings>().Execute();
        provider.GetRequiredService<LoadHudSheet>().Execute();
        provider.GetRequiredService<LoadWorld>().Execute();

        // main.js calls Resize with the real size before the first frame.
        Raylib.InitWindow(ScreenLayout.Width, ScreenLayout.Height, title: "Beacon");
        provider.GetRequiredService<CreateVirtualScreen>().Execute();
        provider.GetRequiredService<LoadSpriteTextures>().Execute();
        _runFrame = provider.GetRequiredService<RunFrame>();
        _input = provider.GetRequiredService<InputState>();
        _reload = provider.GetRequiredService<WorldReloadState>();
    }

    /// <summary>Called by main.js from requestAnimationFrame; the browser owns the loop, so nothing here blocks.</summary>
    [JSExport]
    internal static void Frame(double elapsedSeconds) => _runFrame?.Execute(elapsedSeconds);

    /// <summary>Called by main.js when the URL is <c>/enemy_test/{name}</c>; the next frame loads that enemy's test map.</summary>
    [JSExport]
    internal static void RequestEnemyTest(string name) {
        if (_input is { } input)
        {
            input.RequestedEnemyTest = name;
        }
    }

    /// <summary>Called by main.js after each frame: whether to fetch the world now.</summary>
    [JSExport]
    internal static bool TakeWorldRequest()
    {
        if (_reload is not { Requested: true } reload)
        {
            return false;
        }

        (reload.Requested, reload.Fetching) = (false, true);
        return true;
    }

    /// <summary>Called by main.js with the fetched world; the next frame loads it.</summary>
    [JSExport]
    internal static void ReceiveWorld(byte[] archive)
    {
        if (_reload is { } reload)
        {
            (reload.Archive, reload.Fetching) = (archive, false);
        }
    }

    /// <summary>Called by main.js when the world could not be fetched.</summary>
    [JSExport]
    internal static void ReceiveWorldError(string reason)
    {
        if (_reload is { } reload)
        {
            (reload.Error, reload.Fetching) = (reason, false);
        }
    }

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
