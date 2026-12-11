namespace Beacon.PixelSnap.Commands.Cli;

/// <summary>
/// One run: load, convert, report. Returns the exit code: 0, or 1 when the image cannot be read or written, or does
/// not hold the requested tile layout.
/// </summary>
public sealed class RunPixelSnap(
    LoadRgbaImage loadRgbaImage,
    ConvertImage convertImage,
    ConvertTileSheet convertTileSheet)
{
    public int Execute(PixelSnapOptions options, TextWriter output, TextWriter error)
    {
        RgbaImage source;
        try
        {
            source = loadRgbaImage.Execute(options.InputPath);
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            // stb_image reports an undecodable file as a plain Exception.
            error.WriteLine($"Could not read {options.InputPath}: {e.Message}");
            return 1;
        }

        Conversion conversion;
        try
        {
            conversion = options.Tiles is null
                ? convertImage.Execute(source, options)
                : convertTileSheet.Execute(source, options);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            error.WriteLine($"Could not write next to {options.InputPath}: {e.Message}");
            return 1;
        }

        if (conversion.Error is not null)
        {
            error.WriteLine(conversion.Error);
            return 1;
        }

        output.Write(conversion.Report);
        return 0;
    }
}
