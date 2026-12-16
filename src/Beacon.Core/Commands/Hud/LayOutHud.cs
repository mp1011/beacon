namespace Beacon.Core.Commands.Hud;

/// <summary>
/// The pieces of the HUD panel in drawing order: the tiled background, the light icon, the border over it, then a heart
/// per <see cref="PlayerVitals.HitpointsPerHeart"/> of maximum health (filled ones first), the light count and, at the
/// right end, a gem per Dark Level above 0, as many of the rightmost ones dark as the player's Dark Level.
/// </summary>
public sealed class LayOutHud(HudSheet sheet, PlayerVitals vitals, FindPlayerDarkLevel findPlayerDarkLevel)
{
    // The border art's bars start this far in from the corner's top and left; the right bar is flush.
    private const int BorderInset = 1;
    private const int ContentLeft = 12;
    private const int HeartGap = 2;
    private const int IconGap = 12;
    private const int DigitGap = 3;
    private const int HeartDrop = 1;
    private const int ContentRight = 12;
    private const int GemGap = 2;

    public IReadOnlyList<HudPiece> Execute()
    {
        var pieces = new List<HudPiece>();
        var indicators = LayOutIndicators();
        AddBackground(pieces);

        // The light icon is as tall as the panel, so it goes under the border.
        pieces.AddRange(indicators.Where(piece => piece.Region == HudRegions.LightIcon));
        AddBorder(pieces);
        pieces.AddRange(indicators.Where(piece => piece.Region != HudRegions.LightIcon));
        return pieces;
    }

    private void AddBackground(List<HudPiece> pieces)
    {
        var tile = sheet.Regions[HudRegions.Background];
        for (var y = 0; y < ScreenLayout.HudHeight; y += tile.Height)
        {
            for (var x = 0; x < ScreenLayout.Width; x += tile.Width)
            {
                var source = tile with
                {
                    Width = Math.Min(tile.Width, ScreenLayout.Width - x),
                    Height = Math.Min(tile.Height, ScreenLayout.HudHeight - y),
                };
                pieces.Add(new HudPiece(HudRegions.Background, source, Position: new PixelPoint(X: x, Y: y)));
            }
        }
    }

    // The bottom half of the box is the top half flipped vertically.
    private void AddBorder(List<HudPiece> pieces)
    {
        var topLeft = sheet.Regions[HudRegions.BorderTopLeft];
        var topRight = sheet.Regions[HudRegions.BorderTopRight];
        var horizontal = sheet.Regions[HudRegions.BorderHorizontal];
        var vertical = sheet.Regions[HudRegions.BorderVertical];
        var right = ScreenLayout.Width - topRight.Width;

        for (var x = topLeft.Width; x < right; x += horizontal.Width)
        {
            var source = horizontal with { Width = Math.Min(horizontal.Width, right - x) };
            var bottom = ScreenLayout.HudHeight - BorderInset - horizontal.Height;
            pieces.Add(new HudPiece(
                HudRegions.BorderHorizontal,
                source,
                Position: new PixelPoint(X: x, Y: BorderInset)
            ));
            pieces.Add(new HudPiece(
                HudRegions.BorderHorizontal,
                source,
                Position: new PixelPoint(X: x, Y: bottom),
                FlippedVertically: true
            ));
        }

        AddSide(pieces, x: BorderInset, corner: topLeft);
        AddSide(pieces, x: ScreenLayout.Width - vertical.Width, corner: topRight);
        AddCorners(pieces, region: HudRegions.BorderTopLeft, x: 0);
        AddCorners(pieces, region: HudRegions.BorderTopRight, x: right);
    }

    private void AddSide(List<HudPiece> pieces, int x, PixelRect corner)
    {
        var vertical = sheet.Regions[HudRegions.BorderVertical];
        var end = ScreenLayout.HudHeight - corner.Height;
        for (var y = corner.Height; y < end; y += vertical.Height)
        {
            var source = vertical with { Height = Math.Min(vertical.Height, end - y) };
            pieces.Add(new HudPiece(HudRegions.BorderVertical, source, Position: new PixelPoint(X: x, Y: y)));
        }
    }

    private void AddCorners(List<HudPiece> pieces, string region, int x)
    {
        var source = sheet.Regions[region];
        var bottom = ScreenLayout.HudHeight - source.Height;
        pieces.Add(new HudPiece(region, source, Position: new PixelPoint(X: x, Y: 0)));
        pieces.Add(new HudPiece(region, source, Position: new PixelPoint(X: x, Y: bottom), FlippedVertically: true));
    }

    private List<HudPiece> LayOutIndicators()
    {
        var pieces = new List<HudPiece>();
        var x = ContentLeft;
        // Rounded up, so a maximum between hearts still has one for the remainder.
        var hearts = (vitals.MaxHealth + PlayerVitals.HitpointsPerHeart - 1) / PlayerVitals.HitpointsPerHeart;
        for (var i = 0; i < hearts; i++)
        {
            var hitpoints = Math.Clamp(
                value: vitals.Health - i * PlayerVitals.HitpointsPerHeart,
                min: 0,
                max: PlayerVitals.HitpointsPerHeart
            );
            var heart = hitpoints > 0 ? HudRegions.HeartFull : HudRegions.HeartEmpty;
            var missing = hitpoints > 0 ? PlayerVitals.HitpointsPerHeart - hitpoints : 0;
            x = AddCentred(pieces, region: heart, x, drop: HeartDrop, missingHitpoints: missing) + HeartGap;
        }

        x = AddCentred(pieces, region: HudRegions.LightIcon, x: x - HeartGap + IconGap);
        AddCentred(pieces, region: HudRegions.Digit(vitals.LightCharges), x: x + DigitGap);
        AddGems(pieces);
        return pieces;
    }

    private void AddGems(List<HudPiece> pieces)
    {
        var lit = DarkLevelBands.MaxLevel - findPlayerDarkLevel.Execute();
        var width = sheet.Regions[HudRegions.GemFull].Width;
        var x = ScreenLayout.Width - ContentRight - DarkLevelBands.MaxLevel * (width + GemGap) + GemGap;
        for (var i = 0; i < DarkLevelBands.MaxLevel; i++)
        {
            var gem = i < lit ? HudRegions.GemFull : HudRegions.GemEmpty;
            x = AddCentred(pieces, region: gem, x) + GemGap;
        }
    }

    /// <summary>
    /// Adds a region halfway down the panel, lowered by <paramref name="drop"/>, and returns the X just past it.
    /// </summary>
    private int AddCentred(List<HudPiece> pieces, string region, int x, int drop = 0, int missingHitpoints = 0)
    {
        var source = sheet.Regions[region];
        var y = (ScreenLayout.HudHeight - source.Height) / 2 + drop;
        var position = new PixelPoint(X: x, Y: y);
        pieces.Add(new HudPiece(region, source, position) { MissingHitpoints = missingHitpoints });
        return x + source.Width;
    }
}
