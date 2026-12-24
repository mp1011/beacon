namespace Beacon.TileMaker.Views;

/// <summary>A number box for a positive count that may be left blank, which a plain <see cref="NumericUpDown"/> cannot be.</summary>
public sealed class OptionalCountBox : NumericUpDown
{
    /// <summary>Raised when an edit is finished: the box was left, Enter was pressed or an arrow was used.</summary>
    public event EventHandler? EditFinished;

    public OptionalCountBox() => Width = 60;

    /// <summary>The count as typed so far; null if blank.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int? Count
    {
        get => int.TryParse(s: Text, result: out var count) && count > 0
            ? Math.Min(count, Decimal.ToInt32(Maximum))
            : null;
        set
        {
            UserEdit = false;
            Value = value ?? 0;
            UpdateEditText();
        }
    }

    public override void UpButton()
    {
        base.UpButton();
        EditFinished?.Invoke(sender: this, e: EventArgs.Empty);
    }

    public override void DownButton()
    {
        base.DownButton();
        EditFinished?.Invoke(sender: this, e: EventArgs.Empty);
    }

    /// <summary>Takes a blank box as no count; the base class would put the last number back.</summary>
    protected override void ValidateEditText()
    {
        if (string.IsNullOrWhiteSpace(Text)) Count = null;
        else base.ValidateEditText();
        EditFinished?.Invoke(sender: this, e: EventArgs.Empty);
    }

    protected override void UpdateEditText()
    {
        if (UserEdit || Value > 0)
        {
            base.UpdateEditText();
            return;
        }
        ChangingText = true;
        Text = "";
    }
}
