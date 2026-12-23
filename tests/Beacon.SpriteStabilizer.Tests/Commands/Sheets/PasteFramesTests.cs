namespace Beacon.SpriteStabilizer.Tests.Commands.Sheets;

public class PasteFramesTests
{
    private readonly PasteFrames _paste = new(new CutFrames());

    [Fact]
    public void Only_the_named_regions_change_and_other_edits_of_the_sheet_survive()
    {
        var original = TextSprite.Draw("abcd");
        var sheet = TextSprite.Draw("xbck");

        var pasted = _paste.Execute(
            sheet,
            original,
            frames: [TextSprite.Frame(x: 0, y: 0, width: 2, height: 1)],
            images: [TextSprite.Draw("am")]
        );

        Assert.Equal(expected: ["amck"], actual: TextSprite.Read(pasted.Image));
        Assert.Equal(expected: ["xbck"], actual: TextSprite.Read(sheet));
    }

    [Fact]
    public void Where_regions_overlap_an_unchanged_pixel_does_not_undo_the_other_frames_change()
    {
        var original = TextSprite.Draw("abc");
        var frames = new[]
        {
            TextSprite.Frame(x: 0, y: 0, width: 2, height: 1),
            TextSprite.Frame(x: 1, y: 0, width: 2, height: 1),
        };

        var pasted = _paste.Execute(
            sheet: original,
            original,
            frames,
            images: [TextSprite.Draw("am"), TextSprite.Draw("bn")]
        );
        var clash = _paste.Execute(
            sheet: original,
            original,
            frames,
            images: [TextSprite.Draw("am"), TextSprite.Draw("kn")]
        );

        Assert.Equal(expected: ["amn"], actual: TextSprite.Read(pasted.Image));
        Assert.Equal(expected: 0, actual: pasted.Conflicts);
        Assert.Equal(expected: ["akn"], actual: TextSprite.Read(clash.Image));
        Assert.Equal(expected: 1, actual: clash.Conflicts);
    }

    [Fact]
    public void A_sheet_with_a_magenta_background_gets_magenta_where_a_frame_is_cleared()
    {
        var original = TextSprite.Draw("ab");
        original[1, 0] = CutFrames.Background;

        var pasted = _paste.Execute(
            sheet: original,
            original,
            frames: [TextSprite.Frame(x: 0, y: 0, width: 2, height: 1)],
            images: [TextSprite.Draw("..")]
        );

        Assert.Equal(expected: [CutFrames.Background, CutFrames.Background], actual: pasted.Image.Pixels);
    }
}
