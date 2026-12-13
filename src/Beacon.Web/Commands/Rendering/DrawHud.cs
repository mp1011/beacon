namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the HUD panel to its own render target.</summary>
public sealed class DrawHud(LayOutHud layOutHud, SpriteTextures textures, VirtualScreen virtualScreen)
{
    public void Execute()
    {
        Raylib.BeginTextureMode(virtualScreen.HudTarget);
        Raylib.ClearBackground(Color.Black);
        var texture = textures.ByImage[HudSheet.Image];
        foreach (var piece in layOutHud.Execute())
        {
            var source = piece.Source;
            var missing = piece.MissingHitpoints;
            // A negative source height draws the region flipped vertically.
            var height = piece.FlippedVertically ? -source.Height : source.Height;
            Raylib.DrawTextureRec(
                texture: missing == 0 ? texture : textures.FadedHeartHud[missing - 1],
                source: new Rectangle(source.X, source.Y, source.Width, height),
                position: new Vector2(piece.Position.X, piece.Position.Y),
                tint: Color.White
            );
        }

        Raylib.EndTextureMode();
    }
}
