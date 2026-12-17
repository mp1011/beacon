namespace Beacon.WorldMapEditor.Views;

/// <summary>The two dropdowns of Tiles mode: the layer to draw on and which layers to show.</summary>
public sealed class LayerControls : Panel
{
    /// <summary>Raised when either choice changes, so the map can redraw.</summary>
    public event EventHandler? Edited;

    public LayerControls(EditorState state, ListDrawTargets listTargets, SetLayerVisibility setVisibility)
    {
        Location = new Point(x: 0, y: 0);
        Size = new Size(width: 310, height: 66);

        var label = new Label { Text = "Draw on", AutoSize = true, Location = new Point(x: 6, y: 9) };
        var target = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(x: 70, y: 6),
            Width = 230,
        };
        var names = new List<string>();
        void ShowTargets()
        {
            names = listTargets.Execute(state);
            target.Items.Clear();
            target.Items.AddRange([.. names]);
            target.SelectedIndex = state.DrawTarget is { } chosen ? names.IndexOf(chosen) : 0;
        }

        // Regions change in other modes, so the list is read whenever this panel is shown or opened.
        VisibleChanged += (_, _) =>
        {
            if (Visible)
            {
                ShowTargets();
            }
        };
        target.DropDown += (_, _) =>
        {
            ShowTargets();
        };
        target.SelectionChangeCommitted += (_, _) =>
        {
            state.DrawTarget = target.SelectedIndex > 0 ? names[target.SelectedIndex] : null;
            Edited?.Invoke(sender: this, e: EventArgs.Empty);
        };

        var showLabel = new Label { Text = "Show", AutoSize = true, Location = new Point(x: 6, y: 39) };
        var show = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(x: 70, y: 36),
            Width = 230,
        };
        show.Items.AddRange(["Show All Regions", "Show Other Regions Faded", "Show Active Region Only"]);
        show.SelectedIndex = (int)state.LayerVisibility;
        show.SelectionChangeCommitted += (_, _) =>
        {
            setVisibility.Execute(state, visibility: (LayerVisibility)show.SelectedIndex);
            Edited?.Invoke(sender: this, e: EventArgs.Empty);
        };

        Controls.AddRange([label, target, showLabel, show]);
    }
}
