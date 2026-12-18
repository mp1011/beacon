namespace Beacon.WorldMapEditor.Views;

/// <summary>
/// The selected region's properties: its name in Regions mode and, in Secondary Regions mode, also its layer's Order,
/// Parallax X and Y and Repeat X and Y. An edit applies at once; a value that cannot be is marked and not applied.
/// </summary>
public sealed class RegionPropertiesPanel : TableLayoutPanel
{
    private const string EditMaskText = "Edit Mask";
    private const string DoneMaskText = "Done Editing Mask";
    private static readonly Color RejectedColor = Color.MistyRose;

    private readonly EditorState _state;
    private readonly SetRegionLayer _setLayer;
    private readonly Label _name = new() { AutoSize = true };
    private readonly NumericUpDown _order = new() { Minimum = -99, Maximum = 99, Value = -1, Width = 80 };
    private readonly TextBox _parallaxX = new() { Width = 80 };
    private readonly TextBox _parallaxY = new() { Width = 80 };
    private readonly CheckBox _repeatX = new() { AutoSize = true };
    private readonly CheckBox _repeatY = new() { AutoSize = true };
    private readonly Button _editMask = new() { AutoSize = true, Text = EditMaskText };
    private readonly List<Control> _layerControls = [];
    private bool _showing;

    public RegionPropertiesPanel(EditorState state, SetRegionLayer setLayer)
    {
        _state = state;
        _setLayer = setLayer;
        Dock = DockStyle.Right;
        Width = 200;
        ColumnCount = 2;
        Padding = new Padding(left: 6, top: 6, right: 6, bottom: 6);

        var heading = new Font(prototype: Font, newStyle: FontStyle.Bold);
        var title = new Label { Text = "Region", AutoSize = true, Font = heading };
        Controls.Add(title);
        SetColumnSpan(control: title, value: 2);
        AddRow(text: "Name", control: _name, layer: false);
        AddRow(text: "Order", control: _order, layer: true);
        AddRow(text: "Parallax X", control: _parallaxX, layer: true);
        AddRow(text: "Parallax Y", control: _parallaxY, layer: true);
        AddRow(text: "Repeat X", control: _repeatX, layer: true);
        AddRow(text: "Repeat Y", control: _repeatY, layer: true);
        Controls.Add(_editMask);
        SetColumnSpan(control: _editMask, value: 2);
        _layerControls.Add(_editMask);
        _editMask.Click += (_, _) =>
        {
            _state.EditingMask = !_state.EditingMask;
            ShowProperties();
            Edited?.Invoke(sender: this, e: EventArgs.Empty);
        };

        _order.ValueChanged += (_, _) => OrderChanged();
        _parallaxX.TextChanged += (_, _) => Apply();
        _parallaxY.TextChanged += (_, _) => Apply();
        _repeatX.CheckedChanged += (_, _) => Apply();
        _repeatY.CheckedChanged += (_, _) => Apply();
        ShowProperties();
    }

    /// <summary>Raised after an edit that changed the region.</summary>
    public event EventHandler? Edited;

    /// <summary>Shows the selected region, leaving alone what the user typed that means the same value.</summary>
    public void ShowProperties()
    {
        _showing = true;
        var secondary = _state.Mode == EditorMode.SecondaryRegions;
        var index = _state.ActiveSelected;
        var region = index >= 0 && index < _state.ActiveRegions.Count ? _state.ActiveRegions[index] : null;
        _name.Text = region?.Name ?? "(none selected)";
        foreach (var control in _layerControls)
        {
            control.Visible = secondary;
        }

        if (secondary && region?.Layer is { } layer)
        {
            _order.Value = Math.Clamp(value: layer.Order, min: (int)_order.Minimum, max: (int)_order.Maximum);
            ShowNumber(box: _parallaxX, value: layer.ParallaxX);
            ShowNumber(box: _parallaxY, value: layer.ParallaxY);
            _repeatX.Checked = layer.RepeatX;
            _repeatY.Checked = layer.RepeatY;
        }

        foreach (var control in _layerControls)
        {
            control.Enabled = secondary && region is not null;
        }

        _editMask.Text = _state.MaskRegion is null ? EditMaskText : DoneMaskText;
        _showing = false;
    }

    private static void ShowNumber(TextBox box, double value)
    {
        var same = double.TryParse(s: box.Text, provider: CultureInfo.InvariantCulture, result: out var typed)
            && typed == value;
        if (!same)
        {
            box.Text = value.ToString(CultureInfo.InvariantCulture);
        }

        box.BackColor = SystemColors.Window;
    }

    private void AddRow(string text, Control control, bool layer)
    {
        var label = new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Left };
        Controls.Add(label);
        Controls.Add(control);
        if (layer)
        {
            _layerControls.Add(label);
            _layerControls.Add(control);
        }
    }

    /// <summary>Order is never 0, so stepping onto it goes on to the other side.</summary>
    private void OrderChanged()
    {
        if (!_showing && _order.Value == 0)
        {
            var current = _state.SecondaryRegions[_state.SelectedSecondary].Layer?.Order ?? -1;
            _order.Value = current < 0 ? 1 : -1;
            return;
        }

        Apply();
    }

    private void Apply()
    {
        var index = _state.SelectedSecondary;
        if (_showing || _state.Mode != EditorMode.SecondaryRegions || index < 0 || index >= _state.SecondaryRegions.Count)
        {
            return;
        }

        var parallaxX = Parse(_parallaxX);
        var parallaxY = Parse(_parallaxY);
        if (parallaxX is null || parallaxY is null)
        {
            return;
        }

        var layer = new SecondaryLayer(
            Order: (int)_order.Value,
            ParallaxX: parallaxX.Value,
            ParallaxY: parallaxY.Value,
            RepeatX: _repeatX.Checked,
            RepeatY: _repeatY.Checked
        );
        if (_setLayer.Execute(_state, layer) is null)
        {
            Edited?.Invoke(sender: this, e: EventArgs.Empty);
        }
    }

    private static double? Parse(TextBox box)
    {
        var valid = double.TryParse(s: box.Text, provider: CultureInfo.InvariantCulture, result: out var value)
            && double.IsFinite(value);
        box.BackColor = valid ? SystemColors.Window : RejectedColor;
        return valid ? value : null;
    }
}
