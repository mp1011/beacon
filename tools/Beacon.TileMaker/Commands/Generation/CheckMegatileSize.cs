namespace Beacon.TileMaker.Commands.Generation;

public sealed class CheckMegatileSize
{
    public void Execute(Size actual, Size expected)
    {
        if (actual != expected)
            throw new InvalidDataException($"Expected {expected.Width}×{expected.Height}, received {actual.Width}×{actual.Height}.");
    }
}
