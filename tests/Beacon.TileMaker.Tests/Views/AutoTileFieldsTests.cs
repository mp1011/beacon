namespace Beacon.TileMaker.Tests.Views;

public sealed class AutoTileFieldsTests : IDisposable
{
    private readonly AutoTileFields _fields = new();
    private int _changes;

    public AutoTileFieldsTests() => _fields.CountsChanged += (_, _) => _changes++;

    public void Dispose() => _fields.Dispose();

    private (int? X, int? Y) Counts => (_fields.TilesX.Count, _fields.TilesY.Count);

    /// <summary>Changes the text as the keyboard does, without leaving the box.</summary>
    private static void Type(OptionalCountBox box, string text) => box.Controls.OfType<TextBox>().Single().Text = text;

    /// <summary>Leaving the box makes it validate what was typed, as reading its value does.</summary>
    private static void Leave(OptionalCountBox box) => _ = box.Value;

    [Fact]
    public void ShowsTheGivenCountsWithoutReportingAChange()
    {
        _fields.ShowCounts(new Size(width: 3, height: 2));
        Assert.Equal(expected: (3, 2), actual: Counts);

        _fields.ShowCounts(null);
        Assert.Equal(expected: (null, null), actual: Counts);
        Assert.Equal(expected: ("", ""), actual: (_fields.TilesX.Text, _fields.TilesY.Text));
        Assert.Equal(expected: 0, actual: _changes);
    }

    [Fact]
    public void TypingACountBesideABlankBoxSetsThatOneToOne()
    {
        Type(box: _fields.TilesX, text: "2");
        Assert.Equal(expected: (2, 1), actual: Counts);
        Assert.True(_changes > 0);

        _fields.ShowCounts(null);
        Type(box: _fields.TilesY, text: "4");
        Assert.Equal(expected: (1, 4), actual: Counts);
    }

    [Fact]
    public void RetypingACountKeepsTheOther()
    {
        _fields.ShowCounts(new Size(width: 2, height: 2));

        Type(box: _fields.TilesX, text: "");
        Type(box: _fields.TilesX, text: "3");
        Leave(_fields.TilesX);

        Assert.Equal(expected: (3, 2), actual: Counts);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    public void LeavingABoxWithNoCountClearsTheOther(string text)
    {
        _fields.ShowCounts(new Size(width: 2, height: 2));

        Type(box: _fields.TilesY, text);
        Leave(_fields.TilesY);

        Assert.Equal(expected: (null, null), actual: Counts);
        Assert.Equal(expected: ("", ""), actual: (_fields.TilesX.Text, _fields.TilesY.Text));
    }

    [Fact]
    public void TheArrowsGoFromBlankToOneAndBack()
    {
        _fields.TilesX.UpButton();
        Assert.Equal(expected: (1, 1), actual: Counts);

        _fields.TilesX.DownButton();
        Assert.Equal(expected: (null, null), actual: Counts);
    }

    [Fact]
    public void ShowingAnotherTileDropsAnUnfinishedEdit()
    {
        _fields.ShowCounts(new Size(width: 2, height: 2));
        Type(box: _fields.TilesX, text: "");

        _fields.ShowCounts(new Size(width: 5, height: 6));
        Leave(_fields.TilesX);

        Assert.Equal(expected: (5, 6), actual: Counts);
    }
}
