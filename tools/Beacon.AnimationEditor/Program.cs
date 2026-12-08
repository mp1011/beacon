namespace Beacon.AnimationEditor;

public static class Program
{
    /// <summary>Opens <c>src/Content/hero.pixels.json</c> and its image from the repository the tool was built in.</summary>
    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var provider = new ServiceCollection().AddAnimationEditor().BuildServiceProvider();

        var jsonPath = provider.GetRequiredService<LocateHeroSheet>().Execute(AppContext.BaseDirectory);
        using var image = new Bitmap(Path.ChangeExtension(jsonPath, ".png"));
        provider.GetRequiredService<SheetImage>().Image = image;
        provider.GetRequiredService<OpenAnimationDocument>().Execute(provider.GetRequiredService<EditorState>(), jsonPath, image.Size);

        Application.Run(provider.GetRequiredService<EditorForm>());
    }
}
