using System.Runtime.InteropServices.JavaScript;
using Beacon.Core.Composition;
using Beacon.Core.Models.Actors;
using Beacon.Web.Commands.Input;
using Beacon.Web.Commands.Loop;
using Beacon.Web.Commands.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Raylib_cs;

namespace Beacon.Web;

public static partial class Program
{
    private const int ScreenWidth = 640;
    private const int ScreenHeight = 360;

    private static RunFrame? _runFrame;

    public static void Main()
    {
        var provider = new ServiceCollection()
            .AddBeaconCore()
            .AddSingleton<ReadKeyboardInput>()
            .AddSingleton<DrawFrame>()
            .AddSingleton<RunFrame>()
            .BuildServiceProvider();

        var player = provider.GetRequiredService<Player>();
        player.X = (ScreenWidth - player.Width) / 2f;
        player.Y = (ScreenHeight - player.Height) / 2f;

        Raylib.InitWindow(ScreenWidth, ScreenHeight, "Beacon");
        _runFrame = provider.GetRequiredService<RunFrame>();
    }

    /// <summary>Called by main.js from requestAnimationFrame; the browser owns the loop, so nothing here blocks.</summary>
    [JSExport]
    internal static void Frame(double elapsedSeconds) => _runFrame?.Execute(elapsedSeconds);
}
