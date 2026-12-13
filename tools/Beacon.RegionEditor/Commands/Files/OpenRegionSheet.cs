namespace Beacon.RegionEditor.Commands.Files;

/// <summary>
/// Opens a region sheet for editing: its JSON and the <c>.png</c> of the same name beside it. If either cannot be read,
/// the sheet already open stays.
/// </summary>
public sealed class OpenRegionSheet(OpenRegionDocument openRegionDocument, SheetImage sheet)
{
    public void Execute(EditorState state, string jsonPath)
    {
        var imagePath = Path.ChangeExtension(jsonPath, extension: ".png");
        if (!File.Exists(imagePath))
        {
            throw new FileNotFoundException(
                message: $"The sheet's image {imagePath} does not exist.",
                fileName: imagePath
            );
        }

        var image = new Bitmap(imagePath);
        try
        {
            openRegionDocument.Execute(state, jsonPath, imageSize: image.Size);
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
