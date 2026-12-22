namespace Beacon.WorldMapEditor.Views;

/// <summary>
/// A slider for each Dark Level that has a bound, beside its color on the map, setting how many tiles from the light the
/// level reaches (its "Up to Distance"). Moving one applies at once; it stops short of its neighbours.
/// </summary>
public sealed class DarkBandsPanel : TableLayoutPanel
{
    /// <summary>The far end of every slider, unless the file holds a longer distance.</summary>
    private const int LongestDistance = 750;

    private readonly DarkLevelBands _bands;
    private readonly List<(Label Label, TrackBar Slider)> _rows = [];
    private bool _showing;

    public DarkBandsPanel(EditorState state, DarkLevelBands bands, SetDarkBandBound setBound)
    {
        _bands = bands;
        Dock = DockStyle.Right;
        Width = 300;
        AutoScroll = true;
        ColumnCount = 2;
        ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, width: 24));
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width: 100));
        Padding = new Padding(left: 6, top: 6, right: 6, bottom: 6);

        var heading = new Font(prototype: Font, newStyle: FontStyle.Bold);
        AddWide(new Label { Text = "Up to Distance", AutoSize = true, Font = heading });

        // The last level has no bound.
        for (var index = 0; index < DarkLevelBands.MaxLevel; index++)
        {
            var level = index;
            var swatch = new Panel
            {
                BackColor = RenderLightLevels.LevelColors[level],
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(width: 16, height: 16),
            };
            var label = new Label { AutoSize = true, Anchor = AnchorStyles.Left };
            var slider = new TrackBar
            {
                Minimum = 0,
                Maximum = LongestDistance,
                LargeChange = 10,
                TickStyle = TickStyle.None,
                Dock = DockStyle.Fill,
                AccessibleName = $"Level {level} up to distance",
            };
            slider.ValueChanged += (_, _) =>
            {
                if (_showing)
                {
                    return;
                }

                setBound.Execute(state, level, distance: slider.Value);
                Edited?.Invoke(sender: this, e: EventArgs.Empty);
            };
            Controls.Add(swatch);
            Controls.Add(label);
            AddWide(slider);
            _rows.Add((label, slider));
        }

        ShowBands();
    }

    /// <summary>Raised after a slider moved, whether or not that changed its bound.</summary>
    public event EventHandler? Edited;

    /// <summary>Moves the sliders to the bounds in use.</summary>
    public void ShowBands()
    {
        _showing = true;
        foreach (var ((label, slider), band) in _rows.Zip(_bands.Bands))
        {
            var bound = band.UpToDistance ?? 0;
            var value = (int)MathF.Round(bound);
            slider.Maximum = Math.Max(val1: LongestDistance, val2: value);
            slider.Value = value;
            label.Text = $"Level {_rows.IndexOf((label, slider))}: {bound.ToString(CultureInfo.InvariantCulture)} tiles";
        }

        _showing = false;
    }

    private void AddWide(Control control)
    {
        Controls.Add(control);
        SetColumnSpan(control, value: 2);
    }
}
