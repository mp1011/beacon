namespace Beacon.SpriteStabilizer.Tests.Commands.Drawing;

public class EncodeGifTests
{
    /// <summary>Random pixels fill the LZW code table and reset it; flat ones make the longest runs.</summary>
    [Theory]
    [InlineData(2)]
    [InlineData(40)]
    [InlineData(256)]
    public void Frames_and_delays_decode_as_they_went_in(int colors)
    {
        var random = new Random(3);
        var frames = Enumerable.Range(start: 0, count: 3).Select(_ => new RgbaImage(width: 97, height: 83)).ToList();
        foreach (var frame in frames.Take(2))
        {
            for (var i = 0; i < frame.Pixels.Length; i++)
            {
                var shade = (byte)random.Next(colors);
                frame.Pixels[i] = new Rgba(R: shade, G: (byte)(255 - shade), B: 9, A: 255);
            }
        }

        Array.Fill(array: frames[2].Pixels, value: new Rgba(R: 0, G: 255, B: 9, A: 255));

        var gif = new EncodeGif().Execute(frames, delays: [17, 17, 5]);

        using var stream = new MemoryStream(gif);
        var decoded = ImageResult.AnimatedGifFramesFromStream(
            stream,
            requiredComponents: ColorComponents.RedGreenBlueAlpha
        )
            .Select(frame => (Delay: frame.DelayInMs, Data: frame.Data.ToArray()))
            .ToList();
        Assert.Equal(expected: [170, 170, 50], actual: decoded.Select(frame => frame.Delay));
        for (var i = 0; i < frames.Count; i++)
        {
            Assert.Equal(
                expected: frames[i].Pixels.SelectMany(p => new[] { p.R, p.G, p.B, p.A }),
                actual: decoded[i].Data
            );
        }
    }
}
