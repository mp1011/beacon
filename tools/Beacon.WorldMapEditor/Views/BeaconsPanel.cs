namespace Beacon.WorldMapEditor.Views;

/// <summary>
/// The Beacons by tile, in file order, with a button to remove the selected one. The first is where the player starts.
/// In View Light Levels mode each has a checkbox: the checked ones are lit.
/// </summary>
public sealed class BeaconsPanel : Panel
{
    private readonly EditorState _state;
    private readonly ListBox _list = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly CheckedListBox _checks = new()
    {
        Dock = DockStyle.Fill,
        IntegralHeight = false,
        CheckOnClick = true,
        Visible = false,
    };
    private readonly Button _remove = new() { Text = "Re&move", AutoSize = true };
    private bool _showing;

    public BeaconsPanel(EditorState state)
    {
        _state = state;
        Dock = DockStyle.Bottom;
        Height = 260;

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
        buttons.Controls.Add(_remove);
        Controls.Add(_list);
        Controls.Add(_checks);
        Controls.Add(buttons);
        Controls.Add(new Label { Text = "Beacons", Dock = DockStyle.Top, AutoSize = true });

        _list.SelectedIndexChanged += (_, _) =>
        {
            if (!_showing)
            {
                Picked?.Invoke(_list.SelectedIndex);
            }
        };
        _checks.ItemCheck += (_, e) =>
        {
            if (!_showing)
            {
                // The box changes after this event, so the change is applied once it has.
                var index = e.Index;
                var lit = e.NewValue == CheckState.Checked;
                BeginInvoke(() => LitChanged?.Invoke(index, lit));
            }
        };
        _remove.Click += (_, _) => DeleteAsked?.Invoke(sender: this, e: EventArgs.Empty);
        ShowBeacons();
    }

    /// <summary>Raised with the index the user chose in the list.</summary>
    public event Action<int>? Picked;

    public event EventHandler? DeleteAsked;

    /// <summary>Raised with the index of the Beacon the user checked (true) or unchecked (false).</summary>
    public event Action<int, bool>? LitChanged;

    public void ShowBeacons()
    {
        // Setting the list raises SelectedIndexChanged, which must not be taken for the user's choice.
        _showing = true;
        var names = _state.Beacons
            .Select((tile, index) => $"{tile.X}, {tile.Y}{(index == 0 ? "  (start)" : "")}")
            .ToArray();
        if (!names.SequenceEqual(_list.Items.Cast<string>()))
        {
            _list.Items.Clear();
            _list.Items.AddRange(names);
        }

        var checking = _state.Mode == EditorMode.ViewLightLevels;
        _list.Visible = !checking;
        _checks.Visible = checking;
        if (!names.SequenceEqual(_checks.Items.Cast<string>()))
        {
            _checks.Items.Clear();
            _checks.Items.AddRange(names);
        }

        for (var i = 0; i < names.Length; i++)
        {
            _checks.SetItemChecked(index: i, value: _state.LitBeacons.Contains(_state.Beacons[i]));
        }

        _list.SelectedIndex = _state.SelectedBeacon;
        _remove.Enabled = _state.SelectedBeacon >= 0;
        _showing = false;
    }
}
