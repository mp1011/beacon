namespace Beacon.AnimationEditor.Models.Viewing;

/// <summary>
/// How sheet pixels map to the screen: each sheet pixel is <see cref="Scale"/> screen pixels square, and sheet pixel
/// (0,0)'s top-left corner is at screen (<see cref="OriginX"/>, <see cref="OriginY"/>).
/// </summary>
public sealed record FrameView(int Scale, int OriginX, int OriginY)
{
    public double SheetX(int screenX) => (screenX - OriginX) / (double)Scale;

    public double SheetY(int screenY) => (screenY - OriginY) / (double)Scale;

    public int ScreenX(int sheetX) => OriginX + sheetX * Scale;

    public int ScreenY(int sheetY) => OriginY + sheetY * Scale;
}
