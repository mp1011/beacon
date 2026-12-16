namespace Beacon.Core.Tests.Commands.Hud;

public class LayOutHudTests
{
    private const int CornerWidth = 10;
    private const int CornerHeight = 8;

    private readonly HudSheet _sheet = new();
    private readonly PlayerVitals _vitals = new()
    {
        Health = 2 * PlayerVitals.HitpointsPerHeart,
        MaxHealth = 4 * PlayerVitals.HitpointsPerHeart,
        LightCharges = 7,
    };

    private readonly Player _player = new();
    private readonly FindPlayerDarkLevel _findDarkLevel;

    public LayOutHudTests()
    {
        _findDarkLevel = new FindPlayerDarkLevel(
            _player,
            findDarkLevel: TestDarkLevels.Finder(TestDarkLevels.Bands())
        );
        Region(name: HudRegions.Background, width: 7, height: 7);
        Region(name: HudRegions.BorderTopLeft, CornerWidth, CornerHeight);
        Region(name: HudRegions.BorderTopRight, CornerWidth, CornerHeight);
        Region(name: HudRegions.BorderHorizontal, width: 9, height: 3);
        Region(name: HudRegions.BorderVertical, width: 3, height: 5);
        Region(name: HudRegions.HeartFull, width: 8, height: 7);
        Region(name: HudRegions.HeartEmpty, width: 8, height: 7);
        Region(name: HudRegions.LightIcon, width: 12, height: 14);
        Region(name: HudRegions.GemFull, width: 9, height: 15);
        Region(name: HudRegions.GemEmpty, width: 9, height: 15);
        for (var digit = 0; digit <= PlayerVitals.MaxLightCharges; digit++)
        {
            Region(name: HudRegions.Digit(digit), width: 5, height: 6);
        }
    }

    // Each region gets its own row of the pretend sheet, so a piece's source identifies it.
    private void Region(string name, int width, int height) =>
        _sheet.Regions[name] = new PixelRect(X: 3, Y: _sheet.Regions.Count * 20, width, height);

    private LayOutHud Layout() => new(_sheet, _vitals, findPlayerDarkLevel: _findDarkLevel);

    private IReadOnlyList<HudPiece> LayOut() => Layout().Execute();

    private List<HudPiece> Pieces(string region) => LayOut().Where(piece => piece.Region == region).ToList();

    [Fact]
    public void TheCornersSitInThePanelsCornersWithTheBottomTwoFlipped()
    {
        const int right = ScreenLayout.Width - CornerWidth;
        const int bottom = ScreenLayout.HudHeight - CornerHeight;

        Assert.Equal(
            expected: [(new PixelPoint(X: 0, Y: 0), false), (new PixelPoint(X: 0, Y: bottom), true)],
            actual: Pieces(HudRegions.BorderTopLeft).Select(piece => (piece.Position, piece.FlippedVertically))
        );
        Assert.Equal(
            expected: [(new PixelPoint(X: right, Y: 0), false), (new PixelPoint(X: right, Y: bottom), true)],
            actual: Pieces(HudRegions.BorderTopRight).Select(piece => (piece.Position, piece.FlippedVertically))
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HorizontalBordersSpanTheGapBetweenTheCornersWithoutOverlap(bool bottom)
    {
        var run = Pieces(HudRegions.BorderHorizontal).Where(piece => piece.FlippedVertically == bottom).ToList();

        var next = CornerWidth;
        foreach (var piece in run)
        {
            Assert.Equal(expected: next, actual: piece.Position.X);
            next += piece.Source.Width;
        }

        Assert.Equal(expected: ScreenLayout.Width - CornerWidth, actual: next);
    }

    [Fact]
    public void VerticalBordersSpanTheGapBetweenTheCornersOnBothSides()
    {
        var sides = Pieces(HudRegions.BorderVertical).GroupBy(piece => piece.Position.X).ToList();

        Assert.Equal(expected: 2, actual: sides.Count);
        Assert.All(
            collection: sides,
            action: side => Assert.Equal(
                expected: ScreenLayout.HudHeight - 2 * CornerHeight,
                actual: side.Sum(piece => piece.Source.Height)
            )
        );
    }

    [Fact]
    public void CornersThatFillThePanelsHeightLeaveNoVerticalBorder()
    {
        const int half = (ScreenLayout.HudHeight + 1) / 2;
        Region(name: HudRegions.BorderTopLeft, CornerWidth, height: half);
        Region(name: HudRegions.BorderTopRight, CornerWidth, height: half);

        Assert.Empty(Pieces(HudRegions.BorderVertical));
    }

    [Fact]
    public void TheBackgroundIsDrawnFirstAndCoversThePanelExactly()
    {
        var pieces = LayOut();
        var background = pieces.TakeWhile(piece => piece.Region == HudRegions.Background).ToList();

        Assert.Equal(
            expected: ScreenLayout.Width * ScreenLayout.HudHeight,
            actual: background.Sum(piece => piece.Source.Width * piece.Source.Height)
        );
        Assert.DoesNotContain(
            collection: pieces.Skip(background.Count),
            filter: piece => piece.Region == HudRegions.Background
        );
    }

    private IEnumerable<HudPiece> Hearts() => LayOut()
        .Where(piece => piece.Region is HudRegions.HeartFull or HudRegions.HeartEmpty)
        .OrderBy(piece => piece.Position.X);

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(4)]
    public void ShowsAHeartPerTenMaximumHitpointsFullOnesFirst(int full)
    {
        _vitals.Health = full * PlayerVitals.HitpointsPerHeart;

        Assert.Equal(
            expected: Enumerable.Repeat(element: (HudRegions.HeartFull, 0), count: full)
                .Concat(Enumerable.Repeat(element: (HudRegions.HeartEmpty, 0), count: 4 - full)),
            actual: Hearts().Select(piece => (piece.Region, piece.MissingHitpoints))
        );
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(PlayerVitals.HitpointsPerHeart - 1)]
    public void TheLastHeartWithHitpointsIsMissingTheRest(int remainder)
    {
        _vitals.Health = 2 * PlayerVitals.HitpointsPerHeart + remainder;

        Assert.Equal(
            expected:
            [
                (HudRegions.HeartFull, 0),
                (HudRegions.HeartFull, 0),
                (HudRegions.HeartFull, PlayerVitals.HitpointsPerHeart - remainder),
                (HudRegions.HeartEmpty, 0),
            ],
            actual: Hearts().Select(piece => (piece.Region, piece.MissingHitpoints))
        );
    }

    [Fact]
    public void AMaximumBetweenHeartsGetsAHeartForTheRemainder()
    {
        _vitals.MaxHealth = PlayerVitals.HitpointsPerHeart + 1;
        _vitals.Health = _vitals.MaxHealth;

        Assert.Equal(expected: 2, actual: Hearts().Count());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(PlayerVitals.MaxLightCharges)]
    public void ShowsTheLightChargesRightOfTheLightIcon(int lights)
    {
        _vitals.LightCharges = lights;

        var icon = Assert.Single(Pieces(HudRegions.LightIcon));
        var digit = Assert.Single(collection: LayOut(), predicate: piece => piece.Region.StartsWith("digit_"));

        Assert.Equal(expected: HudRegions.Digit(lights), actual: digit.Region);
        Assert.True(digit.Position.X >= icon.Position.X + icon.Source.Width);
    }

    [Fact]
    public void TheLightIconIsDrawnUnderTheBorder()
    {
        var regions = LayOut().Select(piece => piece.Region).ToList();

        var firstBorder = regions.FindIndex(region => region.StartsWith("border_"));
        Assert.True(regions.IndexOf(HudRegions.LightIcon) < firstBorder);
    }

    [Fact]
    public void TheHeartsSitOnePixelBelowTheMiddleOfThePanel()
    {
        var height = _sheet.Regions[HudRegions.HeartFull].Height;

        Assert.All(
            collection: LayOut().Where(piece => piece.Region is HudRegions.HeartFull or HudRegions.HeartEmpty),
            action: heart => Assert.Equal(
                expected: (ScreenLayout.HudHeight - height) / 2 + 1,
                actual: heart.Position.Y
            )
        );
    }

    [Fact]
    public void EveryPieceStaysInsideThePanelAndItsRegion()
    {
        foreach (var piece in LayOut())
        {
            var region = _sheet.Regions[piece.Region];
            Assert.Equal(expected: (region.X, region.Y), actual: (piece.Source.X, piece.Source.Y));
            Assert.InRange(actual: piece.Source.Width, low: 1, high: region.Width);
            Assert.InRange(actual: piece.Source.Height, low: 1, high: region.Height);
            Assert.InRange(actual: piece.Position.X, low: 0, high: ScreenLayout.Width - piece.Source.Width);
            Assert.InRange(actual: piece.Position.Y, low: 0, high: ScreenLayout.HudHeight - piece.Source.Height);
        }
    }

    /// <summary>Stands the player in the middle of the Dark Level's band.</summary>
    private void StandAtLevel(int level) =>
        _player.Position.X = (level * TestDarkLevels.BandWidth + TestDarkLevels.BandWidth / 2) * TileMap.TileSize;

    private List<HudPiece> Gems() => LayOut()
        .Where(piece => piece.Region is HudRegions.GemFull or HudRegions.GemEmpty)
        .OrderBy(piece => piece.Position.X)
        .ToList();

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(DarkLevelBands.MaxLevel)]
    public void TheRightmostGemsGoDarkOnePerDarkLevel(int level)
    {
        StandAtLevel(level);

        Assert.Equal(
            expected: Enumerable.Repeat(element: HudRegions.GemFull, count: DarkLevelBands.MaxLevel - level)
                .Concat(Enumerable.Repeat(element: HudRegions.GemEmpty, count: level)),
            actual: Gems().Select(piece => piece.Region)
        );
    }

    [Fact]
    public void TheGemsSitApartAtTheRightEndOfThePanelInsideTheBorder()
    {
        var gems = Gems();

        var digit = LayOut().Single(piece => piece.Region.StartsWith("digit_"));
        Assert.True(gems[0].Position.X > digit.Position.X + digit.Source.Width);
        Assert.All(
            collection: gems.Zip(gems.Skip(1)),
            action: pair => Assert.True(pair.Second.Position.X >= pair.First.Position.X + pair.First.Source.Width)
        );
        var end = gems[^1].Position.X + gems[^1].Source.Width;
        var side = _sheet.Regions[HudRegions.BorderVertical].Width;
        Assert.InRange(actual: end, low: ScreenLayout.Width * 3 / 4, high: ScreenLayout.Width - side);
    }

    [Fact]
    public void TheGemsFollowThePlayerFromOneFrameToTheNext()
    {
        var layOut = Layout();
        StandAtLevel(0);
        Assert.DoesNotContain(collection: layOut.Execute(), filter: piece => piece.Region == HudRegions.GemEmpty);

        StandAtLevel(2);

        Assert.Equal(expected: 2, actual: layOut.Execute().Count(piece => piece.Region == HudRegions.GemEmpty));
    }
}
