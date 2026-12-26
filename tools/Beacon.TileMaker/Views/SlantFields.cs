namespace Beacon.TileMaker.Views;

/// <summary>The Left Y and Right Y boxes of a slanted tile, shown only for one. They count from 0 (bottom) to 1 (top).</summary>
public sealed class SlantFields : FlowLayoutPanel
{
    private bool showing;

    /// <summary>Raised when the user changes a height, not when <see cref="ShowSlant"/> does.</summary>
    public event EventHandler? SlantChanged;

    public NumericUpDown LeftY { get; } = HeightBox();

    public NumericUpDown RightY { get; } = HeightBox();

    public SlantFields()
    {
        Dock = DockStyle.Fill;
        AutoSize = true;
        Visible = false;
        Controls.AddRange([
            new Label { Text = "Left Y", AutoSize = true }, LeftY,
            new Label { Text = "Right Y", AutoSize = true }, RightY,
        ]);
        foreach (var box in (NumericUpDown[])[LeftY, RightY])
        {
            box.TextChanged += (_, _) =>
            {
                if (!showing) SlantChanged?.Invoke(sender: this, e: EventArgs.Empty);
            };
        }
    }

    /// <summary>The heights as typed so far; null while either is not a number from 0 to 1.</summary>
    public Slant? Slant => HeightIn(LeftY) is { } left && HeightIn(RightY) is { } right
        ? new Slant(LeftY: left, RightY: right)
        : null;

    /// <summary>Shows a tile's heights, or hides the boxes for null.</summary>
    public void ShowSlant(Slant? slant)
    {
        Visible = slant != null;
        if (slant is not { } line) return;
        showing = true;
        LeftY.Value = Math.Clamp(value: (decimal)line.LeftY, min: LeftY.Minimum, max: LeftY.Maximum);
        RightY.Value = Math.Clamp(value: (decimal)line.RightY, min: RightY.Minimum, max: RightY.Maximum);
        showing = false;
    }

    /// <summary>A box whose arrows move the line by one pixel of the tile.</summary>
    private static NumericUpDown HeightBox() => new()
    {
        Minimum = 0,
        Maximum = 1,
        DecimalPlaces = 4,
        Increment = 1m / TilesetSheet.CellSize,
        Width = 70,
    };

    // From the text, as Value only changes once the box is left, and Ctrl+S does not leave it.
    private static double? HeightIn(NumericUpDown box) =>
        decimal.TryParse(s: box.Text, result: out var height) && height >= box.Minimum && height <= box.Maximum
            ? Decimal.ToDouble(height)
            : null;
}
