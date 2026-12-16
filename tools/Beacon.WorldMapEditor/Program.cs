namespace Beacon.WorldMapEditor;

public static class Program
{
    /// <summary>Generates the world from the config of the repository the tool was built in and shows it.</summary>
    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var provider = new ServiceCollection().AddWorldMapEditor().BuildServiceProvider();

        try
        {
            var content = provider.GetRequiredService<LocateContentFolder>().Execute(AppContext.BaseDirectory);
            provider.GetRequiredService<OpenWorld>().Execute(
                state: provider.GetRequiredService<EditorState>(),
                contentDirectory: content
            );
        }
        catch (Exception exception)
        {
            // Without a world there is nothing to show: say why and stop.
            MessageBox.Show(
                text: exception.Message,
                caption: "Beacon World Map Editor",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
            return;
        }

        Application.Run(provider.GetRequiredService<EditorForm>());
    }
}
