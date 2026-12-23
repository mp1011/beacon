namespace Beacon.SpriteStabilizer.Tests.Commands.Drawing;

public class FormatPixelMapTests
{
    private static string[] Map(params RgbaImage[] images)
    {
        var frames = images.Select(image => TextSprite.Frame(
            x: 0,
            y: 0,
            width: image.Width,
            height: image.Height
        )).ToList();
        var animation = new Beacon.SpriteStabilizer.Models.Sheets.AnimationFrames(
            Name: "idle",
            frames,
            Durations: [.. images.Select(_ => 10)]
        );
        return new FormatPixelMap().Execute(animation, images).ReplaceLineEndings("\n").Split('\n');
    }

    [Fact]
    public void One_color_has_one_letter_in_every_frame_and_its_hex_in_the_legend()
    {
        var map = Map(TextSprite.Draw("p.q", "qqq"), TextSprite.Draw("q.p", "p.."));

        // Colors are lettered from dark to light: TextSprite's p is darker than its q.
        Assert.Contains(expected: " 0 a.b", collection: map);
        Assert.Contains(expected: " 0 b.a", collection: map);
        Assert.Contains(expected: " 1 a..", collection: map);
        var p = TextSprite.ColorOf('p');
        Assert.Contains(collection: map, filter: line => line.Contains($"a #{p.R:x2}{p.G:x2}{p.B:x2}"));
    }

    [Fact]
    public void More_colors_than_letters_get_two_characters_each()
    {
        var many = new RgbaImage(width: 80, height: 1);
        for (var x = 0; x < 80; x++)
        {
            many[x, 0] = new Rgba(R: (byte)x, G: 0, B: 0, A: 255);
        }

        var row = Map(many).Single(line => line.StartsWith(" 0 "));

        Assert.Equal(expected: 80, actual: row[3..].Chunk(2).Select(pair => new string(pair)).Distinct().Count());
    }
}
