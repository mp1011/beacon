namespace Beacon.TileMaker.Views;

internal sealed class NewTilesetForm : Form
{
    private readonly TextBox name = new() { Width = 200 };
    private readonly NumericUpDown tilesX = Count();
    private readonly NumericUpDown tilesY = Count();

    private static NumericUpDown Count() => new() { Minimum = 1, Maximum = TilesetSheet.MaxTiles, Value = 8, Width = 60 };

    internal string TilesetName => name.Text.Trim();
    internal int TilesX => Decimal.ToInt32(tilesX.Value);
    internal int TilesY => Decimal.ToInt32(tilesY.Value);

    public NewTilesetForm()
    {
        Text = "New Tileset";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Enabled = false, AutoSize = true };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        var layout = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, Padding = new Padding(8) };
        var sizes = new FlowLayoutPanel { AutoSize = true };
        sizes.Controls.AddRange([new Label { Text = "Tiles X", AutoSize = true }, tilesX,
            new Label { Text = "Tiles Y", AutoSize = true }, tilesY]);
        var buttons = new FlowLayoutPanel { AutoSize = true };
        buttons.Controls.AddRange([ok, cancel]);
        layout.Controls.AddRange([new Label { Text = "Name", AutoSize = true }, name, sizes, buttons]);
        Controls.Add(layout);
        AcceptButton = ok;
        CancelButton = cancel;
        name.TextChanged += (_, _) => ok.Enabled = TilesetName.Length > 0;
    }
}
