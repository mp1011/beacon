namespace Beacon.WorldMapEditor.Views;

/// <summary>The regions by name, with buttons to rename and delete the selected one. A double-click renames it.</summary>
public sealed class RegionsPanel : Panel
{
    private readonly EditorState _state;
    private readonly ListBox _list = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly Button _rename = new() { Text = "&Rename...", AutoSize = true };
    private readonly Button _delete = new() { Text = "&Delete", AutoSize = true };
    private readonly Label _title = new() { Text = "Regions", Dock = DockStyle.Top, AutoSize = true };
    private readonly ListRegionEntries _listEntries;
    private bool _showing;

    public RegionsPanel(EditorState state, ListRegionEntries listEntries)
    {
        _state = state;
        _listEntries = listEntries;
        Dock = DockStyle.Left;
        Width = 180;

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
        buttons.Controls.AddRange([_rename, _delete]);
        Controls.Add(_list);
        Controls.Add(buttons);
        Controls.Add(_title);

        _list.SelectedIndexChanged += (_, _) =>
        {
            if (!_showing)
            {
                Picked?.Invoke(_list.SelectedIndex);
            }
        };
        _list.MouseClick += (_, e) =>
        {
            // Clicking the region already selected changes nothing in the list, but must still look at it.
            if (_list.SelectedIndex >= 0 && _list.IndexFromPoint(e.Location) == _list.SelectedIndex)
            {
                Picked?.Invoke(_list.SelectedIndex);
            }
        };
        _list.DoubleClick += (_, _) => RenameAsked?.Invoke(sender: this, e: EventArgs.Empty);
        _rename.Click += (_, _) => RenameAsked?.Invoke(sender: this, e: EventArgs.Empty);
        _delete.Click += (_, _) => DeleteAsked?.Invoke(sender: this, e: EventArgs.Empty);
        ShowRegions();
    }

    /// <summary>Raised with the row the user chose in the list, also when it was selected already.</summary>
    public event Action<int>? Picked;

    public event EventHandler? RenameAsked;

    public event EventHandler? DeleteAsked;

    public void ShowRegions()
    {
        // Setting the list raises SelectedIndexChanged, which must not be taken for the user's choice.
        _showing = true;
        _title.Text = _state.Mode == EditorMode.SecondaryRegions ? "Secondary Regions" : "Regions";
        var shown = _listEntries.Execute(_state);
        var names = shown.Entries.Select(entry => entry.Label).ToArray();
        if (!names.SequenceEqual(_list.Items.Cast<string>()))
        {
            _list.Items.Clear();
            _list.Items.AddRange(names);
        }

        _list.SelectedIndex = shown.Selected;
        _rename.Enabled = _delete.Enabled = shown.Selected >= 0;
        _showing = false;
    }
}
