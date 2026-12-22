using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;

namespace Beacon.WorldMapEditor.Tests;

internal static class GdiPlusWarmUp
{
    // System.Drawing publishes its encoder cache before filling it, so two test classes making the
    // process's first image save in parallel can get "Value cannot be null. (Parameter 'encoder')".
    // Saving once before any test runs fills the cache on one thread.
    [ModuleInitializer]
    internal static void Run()
    {
        using var image = new Bitmap(width: 1, height: 1);
        using var stream = new MemoryStream();
        image.Save(stream: stream, format: ImageFormat.Png);
    }
}
