namespace Beacon.TileMaker.Tests.Views;

public sealed class SlantFieldsTests : IDisposable
{
    private readonly SlantFields _fields = new();
    private int _changes;

    public SlantFieldsTests() => _fields.SlantChanged += (_, _) => _changes++;

    public void Dispose() => _fields.Dispose();

    /// <summary>Changes the text as the keyboard does, without leaving the box.</summary>
    private static void Type(NumericUpDown box, string text) => box.Controls.OfType<TextBox>().Single().Text = text;

    [Fact]
    public void ShowsATilesHeightsWithoutReportingAChangeAndHidesForNone()
    {
        var slant = new Slant(LeftY: 0.25, RightY: 0.5);

        _fields.ShowSlant(slant);
        Assert.Equal(expected: (slant, true), actual: (_fields.Slant!.Value, _fields.Visible));

        _fields.ShowSlant(null);
        Assert.False(_fields.Visible);
        Assert.Equal(expected: 0, actual: _changes);
    }

    [Fact]
    public void ATypedHeightCountsAtOnceButNotOneOutOfRange()
    {
        _fields.ShowSlant(new Slant(LeftY: 0, RightY: 1));

        Type(box: _fields.RightY, text: 0.5.ToString());
        Assert.Equal(expected: new Slant(LeftY: 0, RightY: 0.5), actual: _fields.Slant);
        Assert.True(_changes > 0);

        Type(box: _fields.RightY, text: "2");
        Assert.Null(_fields.Slant);
    }
}
