namespace Beacon.TileMaker;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var provider = new ServiceCollection().AddPixelSnap().AddSingleton<SnapMegatile>().BuildServiceProvider();
        Application.Run(new TileMakerForm(provider.GetRequiredService<SnapMegatile>()));
    }
}
