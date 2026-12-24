namespace Beacon.TileMaker.Views;

internal sealed class PatternPreview : Control
{
    private readonly int repeats;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Bitmap? Pattern { get; set; }

    public PatternPreview(int repeats)
    {
        this.repeats = repeats;
        Dock = DockStyle.Fill;
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = SystemColors.AppWorkspace;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Pattern is not {} image) return;
        if (PreviewLayout.Fit(client: ClientSize, image: image.Size, repeats) is not { First: var first }) return;
        e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
        for (var y = 0; y < repeats; y++)
            for (var x = 0; x < repeats; x++)
            {
                var copy = first with { X = first.X + x * first.Width, Y = first.Y + y * first.Height };
                e.Graphics.DrawImage(image, rect: copy);
            }
    }
}
