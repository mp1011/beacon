namespace Beacon.TileMaker.Models.References;

public sealed record ReferenceImage(string Path, string Instructions)
{
    public const int Capacity = 5;

    internal static Bitmap Load(string path)
    {
        if (!System.IO.Path.IsPathFullyQualified(path))
            throw new IOException("Enter an absolute image path.");
        using var image = Image.FromFile(path);
        return new Bitmap(image);
    }

    public static List<ReferenceImage> Stage(string directory, ReferenceImage?[] slots)
    {
        if (slots.Length != Capacity)
            throw new InvalidOperationException("Expected " + Capacity + " reference slots.");
        var staged = new List<ReferenceImage>();
        for (var index = 0; index < slots.Length; index++)
        {
            if (slots[index] is not { } slot) continue;
            var path = System.IO.Path.Combine(path1: directory, path2: $"reference-{index + 1}.png");
            using var image = Load(slot.Path);
            image.Save(filename: path, format: System.Drawing.Imaging.ImageFormat.Png);
            staged.Add(slot with { Path = path });
        }
        return staged;
    }
}
