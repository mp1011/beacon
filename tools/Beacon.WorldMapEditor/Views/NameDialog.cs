namespace Beacon.WorldMapEditor.Views;

/// <summary>Asks for a region's name.</summary>
public sealed class NameDialog : Form
{
    private readonly TextBox _name = new() { Dock = DockStyle.Top };

    public NameDialog(string title, string name)
    {
        Text = title;
        ClientSize = new Size(width: 320, height: 100);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        Padding = new Padding(8);

        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
        };
        buttons.Controls.AddRange([cancel, ok]);
        Controls.Add(new Label { Text = "Lowercase letters, digits and _", Dock = DockStyle.Top, AutoSize = true });
        Controls.Add(_name);
        Controls.Add(buttons);
        AcceptButton = ok;
        CancelButton = cancel;
        _name.Text = name;
    }

    public string RegionName => _name.Text;
}
