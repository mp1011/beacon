namespace Beacon.TileMaker;

internal sealed class TileMakerForm : Form
{
    private readonly SnapMegatile snap;
    private readonly TextBox prompt = new() { Multiline = true, Dock = DockStyle.Fill, PlaceholderText = "Describe the seamless pattern" };
    private readonly NumericUpDown columns = TileCount();
    private readonly NumericUpDown rows = TileCount();
    private readonly Button generate = new() { Text = "Generate", AutoSize = true, Enabled = false };
    private readonly Button copy = new() { Text = "Copy", AutoSize = true, Enabled = false };
    private readonly Label status = new() { Text = "Enter a prompt", Dock = DockStyle.Fill, AutoEllipsis = true };
    private readonly PatternPreview single = new(repeats: 1);
    private readonly PatternPreview repeated = new(repeats: 3);
    private readonly CancellationTokenSource closing = new();
    private bool busy;

    private static NumericUpDown TileCount() => new() { Minimum = 1, Maximum = 64, Value = 1, Width = 60 };

    public TileMakerForm(SnapMegatile snap)
    {
        this.snap = snap;
        Text = "Beacon Tile Maker";
        ClientSize = new Size(width: 960, height: 640);
        MinimumSize = new Size(width: 540, height: 380);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 1, Padding = new Padding(8) };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, height: 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height: 64));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height: 44));
        var previews = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        previews.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width: 50));
        previews.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width: 50));
        previews.Controls.Add(single);
        previews.Controls.Add(repeated);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        actions.Controls.AddRange([new Label { Text = "Tiles X", AutoSize = true }, columns,
            new Label { Text = "Tiles Y", AutoSize = true }, rows, generate, copy]);
        layout.Controls.Add(previews);
        layout.Controls.Add(prompt);
        layout.Controls.Add(actions);
        layout.Controls.Add(status);
        Controls.Add(layout);
        prompt.TextChanged += (_, _) => UpdateGenerate();
        generate.Click += async (_, _) => await Generate();
        copy.Click += (_, _) =>
        {
            try { Clipboard.SetImage(single.Pattern!); }
            catch (System.Runtime.InteropServices.ExternalException error) { MessageBox.Show(error.Message); }
        };
        FormClosed += (_, _) =>
        {
            closing.Cancel();
            single.Pattern?.Dispose();
            closing.Dispose();
        };
    }

    private void UpdateGenerate() => generate.Enabled = !busy && !string.IsNullOrWhiteSpace(prompt.Text);

    private async Task Generate()
    {
        busy = true;
        UpdateGenerate();
        string? directory = null;
        var stage = "Starting Codex";
        status.Text = stage;
        try
        {
            directory = Directory.CreateTempSubdirectory("BeaconTileMaker-").FullName;
            var size = new Size(width: Decimal.ToInt32(columns.Value) * 16, height: Decimal.ToInt32(rows.Value) * 16);
            await CodexImage.Generate(
                directory,
                prompt: prompt.Text,
                size,
                started: () => status.Text = stage = "Generating image",
                token: closing.Token
            );
            if (IsDisposed) return;
            status.Text = stage = "Snapping pixels";
            var source = Path.Combine(path1: directory, path2: "source.png");
            var result = await Task.Run(() => snap.Execute(sourcePath: source, expected: size));
            if (IsDisposed) { result.Dispose(); return; }
            var previous = single.Pattern;
            single.Pattern = repeated.Pattern = result;
            single.Invalidate();
            repeated.Invalidate();
            previous?.Dispose();
            copy.Enabled = true;
            status.Text = $"Ready · {size.Width}×{size.Height} pixels";
        }
        catch (Exception error) when (!IsDisposed)
        {
            status.Text = $"{stage} failed — {error.Message}";
            MessageBox.Show(owner: this, text: status.Text, caption: "Tile Maker");
        }
        catch (Exception) when (IsDisposed) { }
        finally
        {
            if (directory != null)
            {
                try { Directory.Delete(path: directory, recursive: true); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            busy = false;
            if (!IsDisposed) UpdateGenerate();
        }
    }
}

