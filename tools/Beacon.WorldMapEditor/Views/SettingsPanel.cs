namespace Beacon.WorldMapEditor.Views;

/// <summary>
/// One text box per setting, grouped, and the New seed button. Each keystroke is applied; a value that cannot be is
/// marked at its box, with the reason in the mark's tooltip and under the boxes.
/// </summary>
public sealed class SettingsPanel : TableLayoutPanel
{
    private static readonly string[] Groups = ["World bounds", "Mountains", "Roughness", "Limits"];
    private static readonly Color RejectedColor = Color.MistyRose;

    private readonly EditorState _state;
    private readonly ApplySettingEdit _applySettingEdit;
    private readonly RollNewSeed _rollNewSeed;
    private readonly Dictionary<SettingField, TextBox> _boxes = [];
    private readonly ErrorProvider _errors = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    private readonly Label _message = new() { AutoSize = true, ForeColor = Color.Firebrick };
    private bool _showing;

    public SettingsPanel(EditorState state, ApplySettingEdit applySettingEdit, RollNewSeed rollNewSeed)
    {
        _state = state;
        _applySettingEdit = applySettingEdit;
        _rollNewSeed = rollNewSeed;
        Dock = DockStyle.Right;
        Width = 310;
        AutoScroll = true;
        ColumnCount = 2;
        Padding = new Padding(left: 6, top: 6, right: 6, bottom: 6);

        foreach (var group in Groups)
        {
            var heading = new Font(prototype: Font, newStyle: FontStyle.Bold);
            AddRow(new Label { Text = group, AutoSize = true, Font = heading });
            foreach (var field in SettingFields.All.Where(field => field.Group == group))
            {
                AddSetting(field);
                if (field.Name == "seed")
                {
                    AddNewSeedButton();
                }
            }
        }

        AddRow(_message);
        ShowSettings();
    }

    /// <summary>Raised after an edit or a new seed, whether or not it changed the world.</summary>
    public event EventHandler? Edited;

    /// <summary>Shows the settings in use, leaving alone what the user typed for the same value or had rejected.</summary>
    public void ShowSettings()
    {
        if (_state.Settings is not { } settings)
        {
            return;
        }

        _showing = true;
        foreach (var (field, box) in _boxes)
        {
            var rejected = _state.Rejected.GetValueOrDefault(field.Name);
            if (rejected is null && !Shows(box, field, settings))
            {
                box.Text = field.Text(settings);
            }

            box.BackColor = rejected is null ? SystemColors.Window : RejectedColor;
            _errors.SetError(control: box, value: rejected?.Error ?? "");
        }

        var errors = _state.Rejected.Values.Select(edit => edit.Error).Distinct();
        _message.Text = string.Join(separator: "\n", values: errors);
        _showing = false;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _errors.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <summary>True if the box already reads as the value, such as "1." for 1.</summary>
    private static bool Shows(TextBox box, SettingField field, WorldGenerationSettings settings) =>
        double.TryParse(
            s: box.Text,
            style: NumberStyles.Float,
            provider: CultureInfo.InvariantCulture,
            result: out var value
        ) && value == field.Get(settings);

    private void AddNewSeedButton()
    {
        var button = new Button { Text = "&New seed", AutoSize = true, Anchor = AnchorStyles.Right };
        button.Click += (_, _) =>
        {
            _rollNewSeed.Execute(_state, ConfirmErase);
            Applied();
        };
        AddRow(button);
    }

    private void AddSetting(SettingField field)
    {
        var box = new TextBox { Width = 90, TextAlign = HorizontalAlignment.Right };
        box.TextChanged += (_, _) =>
        {
            if (!_showing)
            {
                _applySettingEdit.Execute(_state, field, box.Text, ConfirmErase);
                Applied();
            }
        };
        _boxes.Add(key: field, value: box);
        _errors.SetIconPadding(control: box, padding: 3);
        Controls.Add(new Label { Text = field.Name, AutoSize = true, Anchor = AnchorStyles.Left });
        Controls.Add(box);
    }

    private void AddRow(Control control)
    {
        Controls.Add(control);
        SetColumnSpan(control, value: 2);
    }

    /// <summary>Asked before a new world replaces one with drawn tiles.</summary>
    private bool ConfirmErase() =>
        MessageBox.Show(
            owner: this,
            text: "Changing the seed options rebuilds the world and erases all the tiles you have drawn. Continue?",
            caption: "Erase drawn tiles?",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            defaultButton: MessageBoxDefaultButton.Button2
        ) == DialogResult.Yes;

    private void Applied()
    {
        ShowSettings();
        Edited?.Invoke(sender: this, e: EventArgs.Empty);
    }
}
