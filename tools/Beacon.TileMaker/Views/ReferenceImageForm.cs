namespace Beacon.TileMaker.Views;

internal sealed class ReferenceImageForm : Form
{
    private readonly TextBox[] paths = new TextBox[ReferenceImage.Capacity];
    private readonly TextBox[] directions = new TextBox[ReferenceImage.Capacity];
    private readonly PictureBox[] previews = new PictureBox[ReferenceImage.Capacity];
    private readonly CheckBox context = new() { Text = "Include Selected Tiles as Context", AutoSize = true };
    private readonly Bitmap? selectedTiles;
    private readonly List<string> contextFiles = [];
    private int contextRow = -1;
    internal IReadOnlyList<string> ContextFiles => contextFiles;
    private readonly Button save = new() { Text = "OK", DialogResult = DialogResult.OK };
    internal ReferenceImage?[] Slots => paths.Select((box, index) => ReadSlot(index)).ToArray();

    private ReferenceImage? ReadSlot(int index)
    {
        var path = paths[index].Text.Trim().Trim('"');
        return path.Length == 0 ? null : new ReferenceImage(Path: path, Instructions: directions[index].Text);
    }

    internal ReferenceImageForm(ReferenceImage?[] slots, Bitmap? selectedTiles)
    {
        this.selectedTiles = selectedTiles;
        Text = "Edit Reference Images";
        ClientSize = new Size(width: 720, height: 480);
        MinimumSize = new Size(width: 540, height: 410);
        StartPosition = FormStartPosition.CenterParent;
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 7, Padding = new Padding(8) };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width: 50));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width: 50));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, width: 100));
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        foreach (var header in new[] { "Absolute image path", "Instructions", "Preview" })
            table.Controls.Add(new Label { Text = header, AutoSize = true });
        for (var index = 0; index < slots.Length; index++)
        {
            var row = index;
            table.RowStyles.Add(new RowStyle(SizeType.Percent, height: 20));
            paths[row] = new TextBox { Dock = DockStyle.Fill, Text = slots[row]?.Path };
            directions[row] = new TextBox { Dock = DockStyle.Fill, Multiline = true, Text = slots[row]?.Instructions };
            previews[row] = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom };
            table.Controls.Add(paths[row]);
            table.Controls.Add(directions[row]);
            table.Controls.Add(previews[row]);
            paths[row].TextChanged += (_, _) => { Preview(row); ValidateSlots(); };
            Preview(row);
        }
        context.CheckedChanged += (_, _) => ToggleContext();
        var buttons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
        buttons.Controls.AddRange([context, save, cancel]);
        table.Controls.Add(buttons);
        table.SetColumnSpan(control: buttons, value: 3);
        Controls.Add(table);
        AcceptButton = save;
        CancelButton = cancel;
        context.Enabled = selectedTiles != null;
        ValidateSlots();
    }

    private void ToggleContext()
    {
        if (context.Checked)
        {
            var row = Array.FindIndex(array: paths, match: box => box.Text.Trim().Length == 0);
            if (row < 0 || selectedTiles == null) { context.Checked = false; return; }
            var file = Path.Combine(path1: Path.GetTempPath(), path2: $"BeaconTileMaker-context-{Guid.NewGuid():N}.png");
            selectedTiles.Save(filename: file, format: System.Drawing.Imaging.ImageFormat.Png);
            contextFiles.Add(file);
            contextRow = row;
            paths[row].Text = file;
            if (directions[row].Text.Length == 0) directions[row].Text = "Use the selected tiles as context.";
        }
        else if (contextRow >= 0)
        {
            paths[contextRow].Text = "";
            directions[contextRow].Text = "";
            contextRow = -1;
        }
    }

    private void Preview(int row)
    {
        var preview = previews[row];
        preview.Image?.Dispose();
        preview.Image = null;
        if (ReadSlot(row) is not {} slot) return;
        try { preview.Image = ReferenceImage.Load(slot.Path); }
        catch (Exception error) when (error is IOException or ArgumentException or UnauthorizedAccessException or OutOfMemoryException)
        { /* A partially entered or unreadable path leaves the row invalid. */ }
    }

    private void ValidateSlots()
    {
        var slots = Slots;
        save.Enabled = slots.Select((slot, index) => slot == null || previews[index].Image != null).All(valid => valid);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            foreach (var preview in previews) preview?.Image?.Dispose();
        base.Dispose(disposing);
    }
}
