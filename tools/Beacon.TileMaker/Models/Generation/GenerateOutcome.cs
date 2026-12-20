namespace Beacon.TileMaker.Models.Generation;

/// <summary>The result of a Generate run: a snapped image, a failure naming its stage, or a cancellation.</summary>
public sealed record GenerateOutcome(Bitmap? Image, string? Failure, bool Cancelled)
{
    public static GenerateOutcome Succeeded(Bitmap image) => new(Image: image, Failure: null, Cancelled: false);

    public static GenerateOutcome Failed(string stage, string reason) => new(
        Image: null,
        Failure: $"{stage} failed — {reason}",
        Cancelled: false
    );

    public static GenerateOutcome Cancel() => new(Image: null, Failure: null, Cancelled: true);
}
