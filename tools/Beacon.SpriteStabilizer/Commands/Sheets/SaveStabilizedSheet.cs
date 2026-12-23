namespace Beacon.SpriteStabilizer.Commands.Sheets;

/// <summary>Writes the rebuilt frames into the sheet, first keeping an untouched copy of it if there is none.</summary>
public sealed class SaveStabilizedSheet(PasteFrames pasteFrames, SaveRgbaImage saveRgbaImage)
{
    public PastedSheet Execute(LoadedAnimation loaded, IReadOnlyList<RgbaImage> images)
    {
        var pasted = pasteFrames.Execute(loaded.Sheet, loaded.Original, loaded.Animation.Frames, images);
        if (!File.Exists(loaded.Files.Original))
        {
            File.Copy(sourceFileName: loaded.Files.Image, destFileName: loaded.Files.Original);
        }

        saveRgbaImage.Execute(pasted.Image, path: loaded.Files.Image);
        return pasted;
    }
}
