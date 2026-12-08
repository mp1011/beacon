namespace Beacon.AnimationEditor.Commands.Files;

/// <summary>
/// Opens a sprite sheet for editing: its JSON and the <c>.png</c> of the same name beside it. If either cannot be read,
/// the sheet already open stays.
/// </summary>
public sealed class OpenSpriteSheet(OpenAnimationDocument openAnimationDocument, SheetImage sheet)
{
    public void Execute(EditorState state, string jsonPath)
    {
        var imagePath = Path.ChangeExtension(jsonPath, ".png");
        if (!File.Exists(imagePath))
        {
            throw new FileNotFoundException($"The sheet's image {imagePath} does not exist.", imagePath);
        }

        var image = new Bitmap(imagePath);
        try
        {
            openAnimationDocument.Execute(state, jsonPath, image.Size);
        }
        catch
        {
            image.Dispose();
            throw;
        }

        sheet.Image?.Dispose();
        sheet.Image = image;
    }
}
