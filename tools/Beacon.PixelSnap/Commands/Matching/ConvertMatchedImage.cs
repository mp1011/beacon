namespace Beacon.PixelSnap.Commands.Matching;

/// <summary>
/// Snaps an image at the pixel size that draws its first sprite as tall as a frame of a reference sheet, which must
/// hold the same pose. Writes nothing when the sheet cannot be read or there is no height to compare.
/// </summary>
public sealed class ConvertMatchedImage(
    LoadRgbaImage loadRgbaImage,
    FindFirstSprite findFirstSprite,
    ConvertImage convertImage)
{
    public Conversion Execute(RgbaImage source, SizeReference match, PixelSnapOptions options)
    {
        RgbaImage reference;
        try
        {
            reference = loadRgbaImage.Execute(match.Path);
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            // stb_image reports an undecodable file as a plain Exception.
            return Fail($"Could not read {match.Path}: {e.Message}");
        }

        var region = match.Region;
        var place = $"{region.X},{region.Y},{region.Width},{region.Height}";
        if (region.X + region.Width > reference.Width || region.Y + region.Height > reference.Height)
        {
            return Fail($"Region {place} is not inside {match.Path}, which is {reference.Width}x{reference.Height}.");
        }

        if (findFirstSprite.Execute(image: reference, within: region, options.AlphaThreshold) is not { } wanted)
        {
            return Fail($"Region {place} of {match.Path} is empty, so there is no size to match.");
        }

        var everywhere = new PixelRegion(X: 0, Y: 0, source.Width, source.Height);
        if (findFirstSprite.Execute(image: source, within: everywhere, options.AlphaThreshold) is not { } sprite)
        {
            return Fail($"{options.InputPath} is empty, so there is no size to match.");
        }

        var size = (double)sprite.Height / wanted.Height;
        if (size is < DetectPixelGrid.MinSize or > DetectPixelGrid.MaxSize)
        {
            return Fail(string.Create(
                provider: CultureInfo.InvariantCulture,
                handler: $"Matching needs pixel size {size:0.##}, outside {DetectPixelGrid.MinSize}..{DetectPixelGrid.MaxSize}: the first sprite is {sprite.Height} tall, the reference {wanted.Height}."
            ));
        }

        // A row starts at the top of the sprite, so it comes out at exactly the wanted height.
        var conversion = convertImage.Execute(
            source,
            options: options with { PixelSize = size, OffsetY = options.OffsetY ?? sprite.Y % size }
        );
        var report = string.Create(
            provider: CultureInfo.InvariantCulture,
            handler: $"Matched height: the first sprite ({sprite.Height} source pixels, at {sprite.X},{sprite.Y}) is drawn {wanted.Height} tall, as in {place} of {match.Path}. Both must show the same pose.{Environment.NewLine}"
        );
        return conversion with { Report = report + conversion.Report };
    }

    private static Conversion Fail(string error) => new(Report: null, error);
}
