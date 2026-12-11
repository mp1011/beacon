namespace Beacon.AnimationEditor;

public static class Program
{
    /// <summary>Starts on <c>src/Content/hero.pixels.json</c> from the repository the tool was built in; File &gt; Open changes it.</summary>
    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var provider = new ServiceCollection().AddAnimationEditor().BuildServiceProvider();

        var jsonPath = provider.GetRequiredService<LocateHeroSheet>().Execute(AppContext.BaseDirectory);
        provider.GetRequiredService<OpenSpriteSheet>().Execute(
            state: provider.GetRequiredService<EditorState>(),
            jsonPath
        );

        Application.Run(provider.GetRequiredService<EditorForm>());
    }
}
