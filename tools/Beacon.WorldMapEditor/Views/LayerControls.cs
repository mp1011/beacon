namespace Beacon.WorldMapEditor.Views;

/// <summary>The dropdown of Tiles mode that picks which layers to show, the auto tiles checkbox, and a hint while no region is selected to draw in.</summary>
public sealed class LayerControls : Panel
{
    private const string SelectRegionHint = "Select a region in the list to draw in it.";

    private readonly EditorState _state;
    private readonly Label _hint = new() { AutoSize = true, Location = new Point(x: 6, y: 66) };

    /// <summary>Raised when the choice changes, so the map can redraw.</summary>
    public event EventHandler? Edited;

    public LayerControls(EditorState state, SetLayerVisibility setVisibility, SetAutoTiles setAutoTiles)
    {
        _state = state;
        Location = new Point(x: 0, y: 0);
        Size = new Size(width: 310, height: 93);

        var showLabel = new Label { Text = "Show", AutoSize = true, Location = new Point(x: 6, y: 9) };
        var show = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(x: 70, y: 6),
            Width = 230,
        };
        show.Items.AddRange(["Show All Regions", "Show Other Regions Faded", "Show Active Region Only"]);
        show.SelectedIndex = (int)state.LayerVisibility;
        show.SelectionChangeCommitted += (_, _) =>
        {
            setVisibility.Execute(state, visibility: (LayerVisibility)show.SelectedIndex);
            Edited?.Invoke(sender: this, e: EventArgs.Empty);
        };

        var autoTiles = new CheckBox
        {
            Text = "Enable Auto Tiles",
            AutoSize = true,
            Location = new Point(x: 9, y: 36),
            Checked = state.AutoTiles,
        };
        autoTiles.CheckedChanged += (_, _) => setAutoTiles.Execute(state, enabled: autoTiles.Checked);

        Controls.AddRange([showLabel, show, autoTiles, _hint]);
        ShowHint();
    }

    /// <summary>Says to select a region while none is selected.</summary>
    public void ShowHint() =>
        _hint.Text = _state.ActiveSelected >= 0 && _state.ActiveSelected < _state.ActiveRegions.Count ? "" : SelectRegionHint;
}
