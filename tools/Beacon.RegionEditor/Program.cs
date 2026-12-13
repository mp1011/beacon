namespace Beacon.RegionEditor;

public static class Program
{
    /// <summary>Starts on <c>src/Content/hud.pixels.json</c> from the repository the tool was built in; Open changes it.</summary>
    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var provider = new ServiceCollection().AddRegionEditor().BuildServiceProvider();

        var jsonPath = provider.GetRequiredService<LocateHudSheet>().Execute(AppContext.BaseDirectory);
        provider.GetRequiredService<OpenRegionSheet>().Execute(
            state: provider.GetRequiredService<EditorState>(),
            jsonPath
        );

        Application.Run(provider.GetRequiredService<EditorForm>());
    }
}
