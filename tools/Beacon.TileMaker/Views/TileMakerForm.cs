namespace Beacon.TileMaker.Views;

[ExceedsDependencyLimit("the window wires each action to its own Command; grouping them would be artificial")]
internal sealed class TileMakerForm : Form
{
    private readonly RunGenerateWorkflow generateWorkflow;
    private readonly LoadTileset loadTileset;
    private readonly SaveTileset saveTileset;
    private readonly FindInsertArea findInsertArea;
    private readonly ExtractTiles extractTiles;
    private readonly FindOverwrittenCells findOverwrittenCells;
    private readonly InsertArtwork insertArtwork;
    private readonly SetTileMetadata setTileMetadata;
    private readonly SetAutoTiles setAutoTiles;
    private readonly SetSlant setSlant;
    private readonly ValidateAutoRegion validateAutoRegion;
    private readonly OpenTile openTile;
    private readonly CollectPalette collectPalette;
    private readonly TileEditor editor;
    private readonly TextBox prompt = new() { Multiline = true, Dock = DockStyle.Fill, PlaceholderText = "Describe the seamless pattern" };
    private readonly NumericUpDown columns = TileCount();
    private readonly NumericUpDown rows = TileCount();
    private readonly Button generate = new() { Text = "Generate", AutoSize = true, Enabled = false };
    private readonly Button insert = new() { Text = "Insert into Tile Set", AutoSize = true, Enabled = false };
    private readonly Label status = new() { Text = "Enter a prompt", Dock = DockStyle.Fill, AutoEllipsis = true };
    private readonly CancellationTokenSource closing = new();
    private readonly Button editReferences = new() { Text = "Edit Reference Images", AutoSize = true };
    private readonly TilesetPanel tilesetPanel = new();
    private readonly NumericUpDown sheetColumns = TileCount();
    private readonly NumericUpDown sheetRows = TileCount();
    private readonly Label sheetName = new() { Text = "No tileset (File → New)", AutoSize = true };
    private readonly FlowLayoutPanel sheetSizes = new() { Dock = DockStyle.Fill, AutoSize = true, Enabled = false };
    private ReferenceImage?[] references = new ReferenceImage?[ReferenceImage.Capacity];
    private readonly ComboBox tileType = new() { Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox tileTags = new() { Width = 200, PlaceholderText = "comma-separated tags" };
    private readonly Label tileLabel = new() { Text = "No tile selected", AutoSize = true };
    private readonly FlowLayoutPanel tileMetadata = new() { Dock = DockStyle.Fill, AutoSize = true, Enabled = false };
    private readonly SlantFields slantFields = new();
    private readonly AutoTileFields autoFields = new() { Enabled = false };
    private bool updatingSheetControls;
    private readonly List<string> contextFiles = [];
    private bool busy;

    private static NumericUpDown TileCount() => new() { Minimum = 1, Maximum = TilesetSheet.MaxTiles, Value = 1, Width = 60 };

    public TileMakerForm(
        RunGenerateWorkflow generateWorkflow,
        LoadTileset loadTileset,
        SaveTileset saveTileset,
        FindInsertArea findInsertArea,
        ExtractTiles extractTiles,
        FindOverwrittenCells findOverwrittenCells,
        InsertArtwork insertArtwork,
        SetTileMetadata setTileMetadata,
        SetAutoTiles setAutoTiles,
        SetSlant setSlant,
        ValidateAutoRegion validateAutoRegion,
        OpenTile openTile,
        CollectPalette collectPalette,
        TileEditor editor)
    {
        this.generateWorkflow = generateWorkflow;
        this.loadTileset = loadTileset;
        this.saveTileset = saveTileset;
        this.findInsertArea = findInsertArea;
        this.extractTiles = extractTiles;
        this.findOverwrittenCells = findOverwrittenCells;
        this.insertArtwork = insertArtwork;
        this.setTileMetadata = setTileMetadata;
        this.setAutoTiles = setAutoTiles;
        this.setSlant = setSlant;
        this.validateAutoRegion = validateAutoRegion;
        this.openTile = openTile;
        this.collectPalette = collectPalette;
        this.editor = editor;
        Text = "Beacon Tile Maker";
        ClientSize = new Size(width: 1200, height: 660);
        MinimumSize = new Size(width: 700, height: 400);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 1, Padding = new Padding(8) };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, height: 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height: 64));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height: 44));
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        actions.Controls.AddRange([new Label { Text = "Tiles X", AutoSize = true }, columns,
            new Label { Text = "Tiles Y", AutoSize = true }, rows, generate, insert, editReferences]);
        layout.Controls.Add(editor);
        layout.Controls.Add(prompt);
        layout.Controls.Add(actions);
        layout.Controls.Add(status);
        var tileset = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Padding = new Padding(8) };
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
        slantFields.SlantChanged += (_, _) => CommitSlant();
        tileset.Controls.Add(slantFields);
        autoFields.CountsChanged += (_, _) => CommitAutoTiles();
        tileset.Controls.Add(autoFields);
        tilesetPanel.SelectionChanged += (_, _) => { OpenSelectedTile(); ShowTileMetadata(); UpdateInsert(); };
        editor.CanvasChanged += (_, _) => UpdateInsert();
        tileType.SelectedIndexChanged += (_, _) => CommitTileMetadata();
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
            using var selectedTiles = ExtractSelectedTiles();
            using var referenceEditor = new ReferenceImageForm(slots: references, selectedTiles);
            var result = referenceEditor.ShowDialog(this);
            contextFiles.AddRange(referenceEditor.ContextFiles);
            if (result != DialogResult.OK) return;
            references = referenceEditor.Slots;
            var count = references.Count(slot => slot != null);
            editReferences.Text = count == 0 ? "Edit Reference Images" : $"Edit Reference Images ({count})";
        };
        insert.Click += (_, _) => InsertArtwork();
        FormClosed += (_, _) =>
        {
            closing.Cancel();
            foreach (var file in contextFiles) { try { File.Delete(file); } catch (IOException) { } catch (UnauthorizedAccessException) { } }
            tilesetPanel.Sheet?.Dispose();
            closing.Dispose();
        };
    }

    private Bitmap? ExtractSelectedTiles() => tilesetPanel.Sheet is { } sheet
        ? extractTiles.Execute(
            sheet,
            tilesX: Decimal.ToInt32(columns.Value),
            tilesY: Decimal.ToInt32(rows.Value)
        )
        : null;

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
        try { loaded = loadTileset.Execute(picker.FileName); }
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
        try { saveTileset.Execute(sheet, pngPath: path); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Runtime.InteropServices.ExternalException)
        {
            MessageBox.Show(owner: this, text: error.Message, caption: "Cannot save tileset");
        }
    }

    /// <summary>Shows the selected tile for editing, unless something is shown already: then a click only selects.</summary>
    private void OpenSelectedTile()
    {
        if (editor.Canvas != null || tilesetPanel.Sheet is not { } sheet) return;
        if (openTile.Execute(sheet) is { } canvas) editor.ShowCanvas(canvas);
    }

    private void ShowTileMetadata()
    {
        updatingSheetControls = true;
        if (tilesetPanel.Sheet is { Selected: { } cell } sheet)
        {
            tileLabel.Text = TilesetSheet.TileKey(cell.X, cell.Y);
            ShowTileType(sheet.TypeAt(cell.X, cell.Y));
            tileTags.Text = string.Join(separator: ", ", values: sheet.TagsAt(cell.X, cell.Y));
            autoFields.ShowCounts(sheet.AutoTilesAt(cell.X, cell.Y));
            slantFields.ShowSlant(sheet.SlantAt(cell.X, cell.Y));
            tileMetadata.Enabled = true;
        }
        else
        {
            tileLabel.Text = "No tile selected";
            ShowTileType(null);
            tileTags.Text = "";
            autoFields.ShowCounts(null);
            slantFields.ShowSlant(null);
            tileMetadata.Enabled = false;
        }
        ShowAutoFieldState();
        updatingSheetControls = false;
    }

    /// <summary>Selects the type in the list, first adding one the list lacks, so that a sheet's own value is shown and kept.</summary>
    private void ShowTileType(string? type)
    {
        if (string.IsNullOrWhiteSpace(type))
        {
            tileType.SelectedIndex = -1;
            return;
        }
        if (!tileType.Items.Contains(type)) tileType.Items.Add(type);
        tileType.SelectedItem = type;
    }

    /// <summary>Writes the fields into the selected cell when valid; an empty type on a cell with no entry stays untouched.</summary>
    private void CommitTileMetadata()
    {
        if (updatingSheetControls || tilesetPanel.Sheet is not { Selected: { } cell } sheet) return;
        if (string.IsNullOrWhiteSpace(tileType.Text)) return;
        setTileMetadata.Execute(sheet, cell.X, cell.Y, type: tileType.Text, tags: tileTags.Text.Split(','));
        slantFields.ShowSlant(sheet.SlantAt(cell.X, cell.Y));
        tilesetPanel.Invalidate();
        ShowAutoFieldState();
    }

    private void CommitSlant()
    {
        if (updatingSheetControls || tilesetPanel.Sheet is not { Selected: { } cell } sheet) return;
        if (sheet.SlantAt(cell.X, cell.Y) == null || slantFields.Slant is not { } slant) return;
        setSlant.Execute(sheet, cell.X, cell.Y, slant);
        tilesetPanel.Invalidate();
    }

    private void CommitAutoTiles()
    {
        if (updatingSheetControls || tilesetPanel.Sheet is not { Selected: { } cell } sheet) return;
        if (sheet.MetadataAt(cell.X, cell.Y) == null) return;
        setAutoTiles.Execute(
            sheet: sheet,
            x: cell.X,
            y: cell.Y,
            tilesX: autoFields.TilesX.Count,
            tilesY: autoFields.TilesY.Count
        );
        ShowAutoFieldState();
    }

    /// <summary>Allows the auto fields only on a tile with a type, and shades them when the region has a problem.</summary>
    private void ShowAutoFieldState()
    {
        IReadOnlyList<string> problems = [];
        if (tilesetPanel.Sheet is { Selected: { } cell } sheet)
        {
            autoFields.Enabled = sheet.MetadataAt(cell.X, cell.Y) != null;
            problems = validateAutoRegion.Execute(sheet, cell.X, cell.Y);
        }
        else
        {
            autoFields.Enabled = false;
        }
        autoFields.ShowProblem(problems.Count > 0);
        if (problems.Count > 0) status.Text = string.Join(separator: "; ", values: problems);
    }

    private void ResizeSheet()
    {
        if (updatingSheetControls || tilesetPanel.Sheet is not {} sheet) return;
        sheet.Resize(tilesX: Decimal.ToInt32(sheetColumns.Value), tilesY: Decimal.ToInt32(sheetRows.Value));
        tilesetPanel.Invalidate();
        UpdateInsert();
    }

    private static string CellKey(Point cell) => TilesetSheet.TileKey(x: cell.X, y: cell.Y);

    private bool CanInsert(TilesetSheet sheet, Bitmap? pattern) =>
        pattern != null && findInsertArea.Execute(sheet, artworkPixels: pattern.Size) != null;

    private void UpdateInsert()
    {
        var sheet = tilesetPanel.Sheet;
        insert.Enabled = sheet != null && CanInsert(sheet, pattern: editor.Canvas?.Image);
    }

    private void InsertArtwork()
    {
        if (tilesetPanel.Sheet is not { } sheet || editor.Canvas is not { } canvas) return;
        if (!CanInsert(sheet, pattern: canvas.Image)) return;
        var occupied = findOverwrittenCells.Execute(sheet, canvas);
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
        insertArtwork.Execute(sheet, artwork: canvas.Image);
        tilesetPanel.Invalidate();
        status.Text = "Inserted into tile set";
    }

    private void UpdateGenerate() => generate.Enabled = !busy && !string.IsNullOrWhiteSpace(prompt.Text);

    private async Task Generate()
    {
        busy = true;
        UpdateGenerate();
        var size = new Size(width: Decimal.ToInt32(columns.Value) * 16, height: Decimal.ToInt32(rows.Value) * 16);
        try
        {
            var outcome = await generateWorkflow.Execute(
                prompt: prompt.Text,
                references,
                size,
                stageChanged: stage => { if (!IsDisposed) status.Text = stage; },
                token: closing.Token
            );
            if (IsDisposed) { outcome.Image?.Dispose(); return; }
            if (outcome.Image is { } result)
            {
                editor.ShowCanvas(new TileCanvas(image: result, palette: collectPalette.Execute(result)));
                status.Text = $"Ready · {size.Width}×{size.Height} pixels";
            }
            else if (outcome.Failure != null)
            {
                status.Text = outcome.Failure;
                MessageBox.Show(owner: this, text: outcome.Failure, caption: "Tile Maker");
            }
        }
        finally
        {
            busy = false;
            if (!IsDisposed) UpdateGenerate();
        }
    }
}
