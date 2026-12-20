namespace Beacon.TileMaker;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var provider = new ServiceCollection().AddTileMaker().BuildServiceProvider();
        Application.Run(provider.GetRequiredService<TileMakerForm>());
    }
}
