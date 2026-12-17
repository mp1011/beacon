namespace Beacon.WorldMapEditor.Views;

/// <summary>
/// The Beacons by tile, in file order, with a button to remove the selected one. The first is where the player starts.
/// </summary>
public sealed class BeaconsPanel : Panel
{
    private readonly EditorState _state;
    private readonly ListBox _list = new() { Dock = DockStyle.Fill, IntegralHeight = false };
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
        Controls.Add(buttons);
        Controls.Add(new Label { Text = "Beacons", Dock = DockStyle.Top, AutoSize = true });

        _list.SelectedIndexChanged += (_, _) =>
        {
            if (!_showing)
            {
                Picked?.Invoke(_list.SelectedIndex);
            }
        };
        _remove.Click += (_, _) => DeleteAsked?.Invoke(sender: this, e: EventArgs.Empty);
        ShowBeacons();
    }

    /// <summary>Raised with the index the user chose in the list.</summary>
    public event Action<int>? Picked;

    public event EventHandler? DeleteAsked;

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

        _list.SelectedIndex = _state.SelectedBeacon;
        _remove.Enabled = _state.SelectedBeacon >= 0;
        _showing = false;
    }
}
