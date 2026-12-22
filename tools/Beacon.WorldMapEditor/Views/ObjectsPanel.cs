namespace Beacon.WorldMapEditor.Views;

/// <summary>
/// The enemy types, in the order of <c>enemies.json</c>, a button to add one at the centre of the map, and whether those
/// added or dropped fall to the floor.
/// </summary>
public sealed class ObjectsPanel : FlowLayoutPanel
{
    private readonly ComboBox _types = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
    private readonly Button _add = new() { Text = "&Add", AutoSize = true };
    private readonly CheckBox _snap = new() { Text = "&Snap to floor", AutoSize = true };

    public ObjectsPanel(EditorState state, EnemyTypeRegistry registry)
    {
        Dock = DockStyle.Right;
        Width = 200;
        FlowDirection = FlowDirection.TopDown;
        WrapContents = false;
        Padding = new Padding(left: 6, top: 6, right: 6, bottom: 6);

        var names = registry.Types.Select(type => type.Name).ToList();
        foreach (var name in names)
        {
            _types.Items.Add(name);
        }

        _types.SelectedIndex = names.Count > 0 ? 0 : -1;
        _add.Enabled = names.Count > 0;
        _add.Click += (_, _) => AddAsked?.Invoke(names[_types.SelectedIndex]);
        Controls.Add(new Label { Text = "Enemy", AutoSize = true });
        Controls.Add(_types);
        Controls.Add(_add);
        _snap.Checked = state.SnapToFloor;
        _snap.CheckedChanged += (_, _) => state.SnapToFloor = _snap.Checked;
        Controls.Add(_snap);
    }

    /// <summary>Whether the list of types is open, and so takes the keys itself.</summary>
    public bool IsListOpen => _types.DroppedDown;

    /// <summary>Raised with the chosen enemy type's name.</summary>
    public event Action<string>? AddAsked;
}
