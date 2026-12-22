namespace Beacon.WorldMapEditor.Models.Viewing;

/// <summary>
/// How world tiles map to the screen: each tile is <see cref="Scale"/> screen pixels square, and screen (0,0) shows the
/// world position (<see cref="Left"/>, <see cref="Top"/>), in tiles.
/// </summary>
public sealed class WorldView
{
    public double Scale { get; set; } = 1;

    public double Left { get; set; }

    public double Top { get; set; }

    /// <summary>True until the user pans or zooms, so that resizing the window keeps the whole world in it.</summary>
    public bool Fitted { get; set; } = true;

    public double WorldX(double screenX) => Left + screenX / Scale;

    public double WorldY(double screenY) => Top + screenY / Scale;

    /// <summary>The tile at the centre of a canvas showing this view.</summary>
    public TileCoordinate CenterTile(Size canvas) => new(
        X: (int)Math.Floor(WorldX(canvas.Width / 2.0)),
        Y: (int)Math.Floor(WorldY(canvas.Height / 2.0))
    );

    public double ScreenX(double worldX) => (worldX - Left) * Scale;

    public double ScreenY(double worldY) => (worldY - Top) * Scale;
}
