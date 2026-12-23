namespace Beacon.SpriteStabilizer.Tests.Commands.Sheets;

public class CutFramesTests
{
    [Fact]
    public void Each_region_becomes_its_own_image()
    {
        var sheet = TextSprite.Draw("abcd", "efgh");

        var images = new CutFrames().Execute(
            sheet,
            frames: [TextSprite.Frame(
                x: 0,
                y: 0,
                width: 2,
                height: 2
            ), TextSprite.Frame(x: 1, y: 1, width: 3, height: 1)]
        );

        Assert.Equal(expected: ["ab", "ef"], actual: TextSprite.Read(images[0]));
        Assert.Equal(expected: ["fgh"], actual: TextSprite.Read(images[1]));
    }

    [Fact]
    public void The_magenta_the_game_clears_is_transparent()
    {
        var sheet = TextSprite.Draw("ab");
        sheet[1, 0] = CutFrames.Background;

        var image = new CutFrames().Execute(sheet, frames: [TextSprite.Frame(x: 0, y: 0, width: 2, height: 1)])[0];

        Assert.Equal(expected: ["a."], actual: TextSprite.Read(image));
    }

    [Fact]
    public void A_region_outside_the_image_is_refused() => Assert.Throws<FormatException>(() =>
        new CutFrames().Execute(
            sheet: TextSprite.Draw("ab"),
            frames: [TextSprite.Frame(x: 1, y: 0, width: 2, height: 1)]
        ));
}
