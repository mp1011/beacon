using System.Runtime.InteropServices.JavaScript;
using Beacon.Core.Commands.Level;
using Beacon.Core.Commands.View;
using Beacon.Core.Composition;
using Beacon.Core.Models.View;
using Beacon.Web.Commands.Input;
using Beacon.Web.Commands.Loop;
using Beacon.Web.Commands.Rendering;
using Beacon.Web.Models.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Raylib_cs;

namespace Beacon.Web;

public static partial class Program
{
    private static RunFrame? _runFrame;

    public static void Main()
    {
        var provider = new ServiceCollection()
            .AddBeaconCore()
            .AddSingleton<ReadKeyboardInput>()
            .AddSingleton<VirtualScreen>()
            .AddSingleton<CreateVirtualScreen>()
            .AddSingleton<DrawTiles>()
            .AddSingleton<DrawActors>()
            .AddSingleton<DrawWorld>()
            .AddSingleton<DrawToWindow>()
            .AddSingleton<DrawFrame>()
            .AddSingleton<RunFrame>()
            .BuildServiceProvider();

        provider.GetRequiredService<ParseLevelMap>().Execute(ReadEmbeddedLevel("level01.txt"));
        provider.GetRequiredService<SpawnActors>().Execute();
        provider.GetRequiredService<CenterCameraOnPlayer>().Execute();

        // main.js calls Resize with the real size before the first frame.
        Raylib.InitWindow(Camera.ViewWidth, Camera.ViewHeight, "Beacon");
        provider.GetRequiredService<CreateVirtualScreen>().Execute();
        _runFrame = provider.GetRequiredService<RunFrame>();
    }

    private static string ReadEmbeddedLevel(string name)
    {
        using var stream = typeof(Program).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Level '{name}' is not embedded in the web build.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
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
        Raylib.SetWindowSize(width + 1, height);
        Raylib.SetWindowSize(width, height);
    }
}
