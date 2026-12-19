namespace Beacon.TileMaker;

internal sealed class TileMakerForm : Form
{
    private readonly SnapMegatile snap;
    private readonly TextBox prompt = new() { Multiline = true, Dock = DockStyle.Fill, PlaceholderText = "Describe the seamless pattern" };
    private readonly NumericUpDown columns = TileCount();
    private readonly NumericUpDown rows = TileCount();
    private readonly Button generate = new() { Text = "Generate", AutoSize = true, Enabled = false };
    private readonly Button insert = new() { Text = "Insert into Tile Set", AutoSize = true, Enabled = false };
    private readonly Label status = new() { Text = "Enter a prompt", Dock = DockStyle.Fill, AutoEllipsis = true };
    private readonly PatternPreview single = new(repeats: 1);
    private readonly PatternPreview repeated = new(repeats: 3);
    private readonly CancellationTokenSource closing = new();
    private readonly Button editReferences = new() { Text = "Edit Reference Images", AutoSize = true };
    private readonly TilesetPanel tilesetPanel = new();
    private readonly NumericUpDown sheetColumns = TileCount();
    private readonly NumericUpDown sheetRows = TileCount();
    private readonly Label sheetName = new() { Text = "No tileset (File → New)", AutoSize = true };
    private readonly FlowLayoutPanel sheetSizes = new() { Dock = DockStyle.Fill, AutoSize = true, Enabled = false };
    private ReferenceImage?[] references = new ReferenceImage?[ReferenceImage.Capacity];
    private readonly ComboBox tileType = new() { Width = 110 };
    private readonly TextBox tileTags = new() { Width = 200, PlaceholderText = "comma-separated tags" };
    private readonly Label tileLabel = new() { Text = "No tile selected", AutoSize = true };
    private readonly FlowLayoutPanel tileMetadata = new() { Dock = DockStyle.Fill, AutoSize = true, Enabled = false };
    private readonly TextBox autoGroup = new() { Width = 100 };
    private readonly Dictionary<AutoSide, TextBox> autoTiles =
        Enum.GetValues<AutoSide>().ToDictionary(keySelector: side => side, elementSelector: _ => AutoTileNames());
    private readonly FlowLayoutPanel autoFields = new() { Dock = DockStyle.Fill, AutoSize = true, Enabled = false };
    private bool updatingSheetControls;
    private readonly List<string> contextFiles = [];
    private bool busy;

    private static NumericUpDown TileCount() => new() { Minimum = 1, Maximum = TilesetSheet.MaxTiles, Value = 1, Width = 60 };

    private static TextBox AutoTileNames() => new() { Width = 100, PlaceholderText = "AA, AB" };

    /// <summary>A label and its field, kept together when the row wraps.</summary>
    private static FlowLayoutPanel Labelled(string label, Control field)
    {
        var pair = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
        var title = new Label { Text = label, AutoSize = true, MinimumSize = new Size(width: 75, height: 0) };
        pair.Controls.AddRange([title, field]);
        return pair;
    }

    public TileMakerForm(SnapMegatile snap)
    {
        this.snap = snap;
        Text = "Beacon Tile Maker";
        ClientSize = new Size(width: 1200, height: 660);
        MinimumSize = new Size(width: 700, height: 400);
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
            new Label { Text = "Tiles Y", AutoSize = true }, rows, generate, insert, editReferences]);
        layout.Controls.Add(previews);
        layout.Controls.Add(prompt);
        layout.Controls.Add(actions);
        layout.Controls.Add(status);
        var tileset = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(8) };
        tileset.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tileset.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tileset.RowStyles.Add(new RowStyle(SizeType.Percent, height: 100));
        sheetSizes.Controls.AddRange([new Label { Text = "Tiles X", AutoSize = true }, sheetColumns,
            new Label { Text = "Tiles Y", AutoSize = true }, sheetRows]);
        tileset.Controls.Add(sheetName);
        tileset.Controls.Add(sheetSizes);
        tileset.Controls.Add(tilesetPanel);
        tileType.Items.AddRange([.. TilesetSheet.KnownTypes]);
        tileMetadata.Controls.AddRange([tileLabel, new Label { Text = "Type", AutoSize = true }, tileType,
            new Label { Text = "Tags", AutoSize = true }, tileTags]);
        tileset.Controls.Add(tileMetadata);
        autoFields.Controls.Add(Labelled(label: "Auto Group", field: autoGroup));
        foreach (var (side, names) in autoTiles)
        {
            autoFields.Controls.Add(Labelled(label: $"Auto {side}", field: names));
            names.TextChanged += (_, _) => CommitAutoTiles();
        }
        autoGroup.TextChanged += (_, _) => CommitAutoTiles();
        tileset.Controls.Add(autoFields);
        tilesetPanel.SelectionChanged += (_, _) => { ShowTileMetadata(); UpdateInsert(); };
        tileType.TextChanged += (_, _) => CommitTileMetadata();
        tileTags.TextChanged += (_, _) => CommitTileMetadata();
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width: 60));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width: 40));
        root.Controls.Add(layout);
        root.Controls.Add(tileset);
        var file = new ToolStripMenuItem("&File");
        var newItem = new ToolStripMenuItem("&New...");
        newItem.Click += (_, _) => NewTileset();
        var openItem = new ToolStripMenuItem("&Open...");
        openItem.Click += (_, _) => OpenTileset();
        var saveItem = new ToolStripMenuItem("&Save");
        saveItem.ShortcutKeys = Keys.Control | Keys.S;
        saveItem.Click += (_, _) => SaveTileset();
        file.DropDownItems.AddRange([newItem, openItem, saveItem]);
        var menu = new MenuStrip { Dock = DockStyle.Top };
        menu.Items.Add(file);
        Controls.Add(root);
        Controls.Add(menu);
        MainMenuStrip = menu;
        EventHandler resizeSheet = (_, _) => ResizeSheet();
        sheetColumns.ValueChanged += resizeSheet;
        sheetRows.ValueChanged += resizeSheet;
        prompt.TextChanged += (_, _) => UpdateGenerate();

        generate.Click += async (_, _) => await Generate();
        editReferences.Click += (_, _) =>
        {
            using var selectedTiles = tilesetPanel.Sheet?.ExtractSelected(
                tilesX: Decimal.ToInt32(columns.Value),
                tilesY: Decimal.ToInt32(rows.Value)
            );
            using var editor = new ReferenceImageForm(slots: references, selectedTiles);
            var result = editor.ShowDialog(this);
            contextFiles.AddRange(editor.ContextFiles);
            if (result != DialogResult.OK) return;
            references = editor.Slots;
            var count = references.Count(slot => slot != null);
            editReferences.Text = count == 0 ? "Edit Reference Images" : $"Edit Reference Images ({count})";
        };
        insert.Click += (_, _) => InsertArtwork();
        FormClosed += (_, _) =>
        {
            closing.Cancel();
            foreach (var file in contextFiles) { try { File.Delete(file); } catch (IOException) { } catch (UnauthorizedAccessException) { } }
            single.Pattern?.Dispose();
            tilesetPanel.Sheet?.Dispose();
            closing.Dispose();
        };
    }

    private void NewTileset()
    {
        using var dialog = new NewTilesetForm();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        tilesetPanel.Sheet?.Dispose();
        tilesetPanel.Sheet = new TilesetSheet(dialog.TilesetName, tilesX: dialog.TilesX, tilesY: dialog.TilesY);
        sheetName.Text = dialog.TilesetName;
        updatingSheetControls = true;
        sheetColumns.Value = dialog.TilesX;
        sheetRows.Value = dialog.TilesY;
        updatingSheetControls = false;
        sheetSizes.Enabled = true;
    }

    private void OpenTileset()
    {
        var content = Path.Combine(AppContext.BaseDirectory, "src", "Content");
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            if (Directory.Exists(Path.Combine(dir.FullName, "src", "Content"))) { content = Path.Combine(dir.FullName, "src", "Content"); break; }
        using var picker = new OpenFileDialog { InitialDirectory = content, Filter = "PNG images (*.png)|*.png" };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        TilesetSheet loaded;
        try { loaded = TilesetSheet.Load(picker.FileName); }
        catch (Exception error) when (error is IOException or ArgumentException or System.Text.Json.JsonException or System.Runtime.InteropServices.ExternalException or InvalidOperationException)
        {
            MessageBox.Show(owner: this, text: error.Message, caption: "Cannot open tileset");
            return;
        }
        tilesetPanel.Sheet?.Dispose();
        tilesetPanel.Sheet = loaded;
        sheetName.Text = loaded.Name;
        updatingSheetControls = true;
        sheetColumns.Value = Math.Min(loaded.TilesX, TilesetSheet.MaxTiles);
        sheetRows.Value = Math.Min(loaded.TilesY, TilesetSheet.MaxTiles);
        updatingSheetControls = false;
        sheetSizes.Enabled = true;
    }

    private void SaveTileset()
    {
        if (tilesetPanel.Sheet is not { } sheet) return;
        var path = sheet.PngPath;
        if (path == null)
        {
            var content = Path.Combine(AppContext.BaseDirectory, "src", "Content");
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
                if (Directory.Exists(Path.Combine(dir.FullName, "src", "Content"))) { content = Path.Combine(dir.FullName, "src", "Content"); break; }
            using var picker = new SaveFileDialog
            {
                InitialDirectory = Directory.Exists(content) ? content : null,
                FileName = sheet.Name + ".png",
                Filter = "PNG images (*.png)|*.png",
            };
            if (picker.ShowDialog(this) != DialogResult.OK) return;
            path = picker.FileName;
        }
        try { sheet.Save(path); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Runtime.InteropServices.ExternalException)
        {
            MessageBox.Show(owner: this, text: error.Message, caption: "Cannot save tileset");
        }
    }

    private void ShowTileMetadata()
    {
        updatingSheetControls = true;
        if (tilesetPanel.Sheet is { Selected: { } cell } sheet)
        {
            tileLabel.Text = TilesetSheet.TileKey(cell.X, cell.Y);
            tileType.Text = sheet.TypeAt(cell.X, cell.Y) ?? "";
            tileTags.Text = string.Join(separator: ", ", values: sheet.TagsAt(cell.X, cell.Y));
            autoGroup.Text = sheet.AutoGroupAt(cell.X, cell.Y) ?? "";
            foreach (var (side, names) in autoTiles)
                names.Text = string.Join(separator: ", ", values: sheet.AutoTilesAt(cell.X, cell.Y, side));
            tileMetadata.Enabled = true;
        }
        else
        {
            tileLabel.Text = "No tile selected";
            tileType.Text = "";
            tileTags.Text = "";
            autoGroup.Text = "";
            foreach (var names in autoTiles.Values) names.Text = "";
            tileMetadata.Enabled = false;
        }
        ShowAutoFieldState();
        updatingSheetControls = false;
    }

    /// <summary>Writes the fields into the selected cell when valid; an empty type on a cell with no entry stays untouched.</summary>
    private void CommitTileMetadata()
    {
        if (updatingSheetControls || tilesetPanel.Sheet is not { Selected: { } cell } sheet) return;
        if (string.IsNullOrWhiteSpace(tileType.Text)) return;
        sheet.SetMetadata(cell.X, cell.Y, type: tileType.Text, tags: tileTags.Text.Split(','));
        ShowAutoFieldState();
    }

    private void CommitAutoTiles()
    {
        if (updatingSheetControls || tilesetPanel.Sheet is not { Selected: { } cell } sheet) return;
        if (sheet.MetadataAt(cell.X, cell.Y) == null) return;
        sheet.SetAutoGroup(cell.X, cell.Y, group: autoGroup.Text);
        foreach (var (side, names) in autoTiles) sheet.SetAutoTiles(cell.X, cell.Y, side, names: names.Text.Split(','));
        ShowAutoFieldState();
    }

    /// <summary>Allows the auto fields only on a tile with a type, and shades a list that names a cell the sheet lacks.</summary>
    private void ShowAutoFieldState()
    {
        var sheet = tilesetPanel.Sheet;
        autoFields.Enabled = sheet is { Selected: { } cell } && sheet.MetadataAt(cell.X, cell.Y) != null;
        foreach (var names in autoTiles.Values)
        {
            var cells = names.Text.Split(',').Select(name => name.Trim().ToUpperInvariant()).Where(name => name.Length > 0);
            var known = sheet == null || cells.All(sheet.HasCell);
            names.BackColor = known ? SystemColors.Window : Color.MistyRose;
        }
    }

    private void ResizeSheet()
    {
        if (updatingSheetControls || tilesetPanel.Sheet is not {} sheet) return;
        sheet.Resize(tilesX: Decimal.ToInt32(sheetColumns.Value), tilesY: Decimal.ToInt32(sheetRows.Value));
        tilesetPanel.Invalidate();
        UpdateInsert();
    }

    private static string CellKey(Point cell) => TilesetSheet.TileKey(x: cell.X, y: cell.Y);

    private void UpdateInsert() => insert.Enabled = tilesetPanel.Sheet is { } sheet && sheet.CanInsert(single.Pattern);

    private void InsertArtwork()
    {
        if (tilesetPanel.Sheet is not { } sheet || single.Pattern is not { } artwork || !sheet.CanInsert(artwork)) return;
        var occupied = sheet.OccupiedCellsFor(artwork);
        if (occupied.Count > 0)
        {
            var keys = occupied.Select(cell => CellKey(cell));
            var names = string.Join(separator: ", ", values: keys);
            var answer = MessageBox.Show(
                owner: this,
                text: $"Overwrite existing tiles ({names})?",
                caption: "Insert into Tile Set",
                buttons: MessageBoxButtons.OKCancel,
                icon: MessageBoxIcon.Warning
            );
            if (answer != DialogResult.OK) return;
        }
        sheet.Insert(artwork);
        tilesetPanel.Invalidate();
        status.Text = "Inserted into tile set";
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
            var staged = ReferenceImage.Stage(directory, slots: references);
            await CodexImage.Generate(
                directory,
                prompt: prompt.Text,
                references: staged,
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
            UpdateInsert();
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
