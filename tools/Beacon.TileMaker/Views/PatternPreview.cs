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
        var scale = Math.Min(
            val1: ClientSize.Width / (double)(image.Width * repeats),
            val2: ClientSize.Height / (double)(image.Height * repeats)
        );
        if (scale >= 1) scale = Math.Floor(scale);
        var width = Convert.ToInt32(image.Width * scale);
        var height = Convert.ToInt32(image.Height * scale);
        if (width < 1 || height < 1) return;
        var left = (ClientSize.Width - width * repeats) / 2;
        var top = (ClientSize.Height - height * repeats) / 2;
        e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
        for (var y = 0; y < repeats; y++)
            for (var x = 0; x < repeats; x++)
                e.Graphics.DrawImage(image, x: left + x * width, y: top + y * height, width, height);
    }
}


