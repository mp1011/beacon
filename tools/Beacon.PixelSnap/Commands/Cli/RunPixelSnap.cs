namespace Beacon.PixelSnap.Commands.Cli;

/// <summary>One run: load, snap, write, report. Returns the exit code: 0, or 1 when the image cannot be read or written.</summary>
public sealed class RunPixelSnap(
    LoadRgbaImage loadRgbaImage,
    SnapToArtPixels snapToArtPixels,
    WritePixelSnapOutputs writePixelSnapOutputs,
    FormatReport formatReport)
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

        var result = snapToArtPixels.Execute(source, options);

        SnapOutputs outputs;
        try
        {
            outputs = writePixelSnapOutputs.Execute(source, result, options);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            error.WriteLine($"Could not write next to {options.InputPath}: {e.Message}");
            return 1;
        }

        output.Write(formatReport.Execute(source, result, outputs));
        return 0;
    }
}
