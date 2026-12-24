namespace Beacon.TileMaker.Views;

/// <summary>
/// The Auto Tiles X and Auto Tiles Y boxes. Both are filled or both are blank: a count typed beside a blank box sets that one to
/// 1, and leaving a box blank clears the other.
/// </summary>
public sealed class AutoTileFields : FlowLayoutPanel
{
    private bool showing;

    /// <summary>Raised when the user changes a count, not when <see cref="ShowCounts"/> does.</summary>
    public event EventHandler? CountsChanged;

    public OptionalCountBox TilesX { get; } = new() { Maximum = TilesetSheet.MaxTiles };

    public OptionalCountBox TilesY { get; } = new() { Maximum = TilesetSheet.MaxTiles };

    public AutoTileFields()
    {
        Dock = DockStyle.Fill;
        AutoSize = true;
        Controls.AddRange([
            new Label { Text = "Auto Tiles X", AutoSize = true }, TilesX,
            new Label { Text = "Auto Tiles Y", AutoSize = true }, TilesY,
        ]);
        Link(box: TilesX, partner: TilesY);
        Link(box: TilesY, partner: TilesX);
    }

    private void Link(OptionalCountBox box, OptionalCountBox partner)
    {
        box.TextChanged += (_, _) =>
        {
            if (showing) return;
            if (box.Count != null && partner.Count == null) Show(box: partner, count: 1);
            CountsChanged?.Invoke(sender: this, e: EventArgs.Empty);
        };
        // Only once the edit is finished, so that emptying a box to type another count keeps the partner's.
        box.EditFinished += (_, _) =>
        {
            if (!showing && box.Count == null) Show(box: partner, count: null);
        };
    }

    private void Show(OptionalCountBox box, int? count)
    {
        showing = true;
        box.Count = count;
        showing = false;
    }

    /// <summary>Shows the size of a region, or blank boxes for null.</summary>
    public void ShowCounts(Size? region)
    {
        Show(box: TilesX, count: region?.Width);
        Show(box: TilesY, count: region?.Height);
    }

    /// <summary>Shades both boxes when the region they give has a problem.</summary>
    public void ShowProblem(bool bad) =>
        TilesX.BackColor = TilesY.BackColor = bad ? Color.MistyRose : SystemColors.Window;
}
