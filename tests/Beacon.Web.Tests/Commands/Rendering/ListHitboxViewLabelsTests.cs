namespace Beacon.Web.Tests.Commands.Rendering;

public class ListHitboxViewLabelsTests
{
    private readonly DiagnosticsState _diagnostics = new() { ShowHitboxes = true };
    private readonly Orc _orc = new() { Position = { X = 200, Y = 50 }, Stamina = 25, StaminaLimit = 60 };
    private readonly Orc _other = new() { Position = { X = 300, Y = 70 }, Stamina = 7, StaminaLimit = 40 };

    private IReadOnlyList<(string Text, PixelPoint Anchor)> List(params Orc[] orcs)
    {
        var roster = new EnemyRoster();
        roster.Orcs.AddRange(orcs);
        return new ListHitboxViewLabels(_diagnostics, roster).Execute();
    }

    [Fact]
    public void ShowsTheOrcsCurrentStaminaAndLimitJustAboveItsBox()
    {
        Assert.Equal(
            expected: [("25/60", new PixelPoint(X: _orc.BoxCentreX, Y: _orc.BoxTop - ListHitboxViewLabels.Gap))],
            actual: List(_orc)
        );
    }

    [Fact]
    public void LabelsEveryOrcOverItsOwnBoxWithItsOwnStamina()
    {
        Assert.Equal(
            expected:
            [
                ("25/60", new PixelPoint(X: _orc.BoxCentreX, Y: _orc.BoxTop - ListHitboxViewLabels.Gap)),
                ("7/40", new PixelPoint(X: _other.BoxCentreX, Y: _other.BoxTop - ListHitboxViewLabels.Gap)),
            ],
            actual: List(_orc, _other)
        );
    }

    [Fact]
    public void LabelsEveryJawBatAlongsideTheOrcs()
    {
        var jawBat = new JawBat { Position = { X = 400, Y = 90 }, Stamina = 3, StaminaLimit = 12 };
        var roster = new EnemyRoster();
        roster.Orcs.Add(_orc);
        roster.JawBats.Add(jawBat);

        Assert.Equal(
            expected:
            [
                ("25/60", new PixelPoint(X: _orc.BoxCentreX, Y: _orc.BoxTop - ListHitboxViewLabels.Gap)),
                ("3/12", new PixelPoint(X: jawBat.BoxCentreX, Y: jawBat.BoxTop - ListHitboxViewLabels.Gap)),
            ],
            actual: new ListHitboxViewLabels(_diagnostics, roster).Execute()
        );
    }

    [Fact]
    public void ListsNothingWhileTheViewIsOff()
    {
        _diagnostics.ShowHitboxes = false;

        Assert.Empty(List(_orc));
    }
}
