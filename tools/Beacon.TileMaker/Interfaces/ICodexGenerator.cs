namespace Beacon.TileMaker.Interfaces;

/// <summary>Runs the image generator in a working directory, which must end up holding source.png.</summary>
public interface ICodexGenerator
{
    Task Execute(string directory, string prompt, List<ReferenceImage> references, Size size, Action started, CancellationToken token);
}
