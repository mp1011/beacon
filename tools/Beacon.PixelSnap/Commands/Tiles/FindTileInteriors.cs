namespace Beacon.PixelSnap.Commands.Tiles;

/// <summary>
/// Where each tile's art sits: between the separator lines found near multiples of <c>length / count</c>, or, when
/// there are none between tiles, in equal cells.
/// </summary>
/// <remarks>
/// A separator is narrow and near its expected position, so dark tile art elsewhere is ignored. The layout is not
/// found when only some boundaries have a separator, or when the image has a full set of separators for a count that
/// does not divide the requested one (3 on an 8-tile sheet would otherwise pass for a sheet without separators).
/// </remarks>
public sealed class FindTileInteriors(MeasureSeparatorLines measureSeparatorLines)
{
    /// <summary>How far a separator's center may be from its expected position, as a share of the tile pitch.</summary>
    public const double PositionSlack = 0.04;

    /// <summary>The widest a separator may be, as a share of the tile pitch.</summary>
    public const double MaxWidth = 0.08;

    /// <summary>Floors for small tiles: a few pixels of separator are normal at any tile size.</summary>
    public const double MinSlack = 3;

    public const double MinMaxWidth = 6;

    /// <summary>The largest other layout looked for, and the smallest tile pitch it may have.</summary>
    private const int MaxOtherCount = 64;

    private const int MinOtherPitch = 8;

    public TileLayout Execute(RgbaImage image, TileCount tiles)
    {
        var columns = Spans(
            runs: measureSeparatorLines.Execute(image, ProfileAxis.X),
            length: image.Width,
            count: tiles.Columns
        );
        var rows = Spans(
            runs: measureSeparatorLines.Execute(image, ProfileAxis.Y),
            length: image.Height,
            count: tiles.Rows
        );
        if (columns is null || rows is null)
        {
            return new TileLayout(
                Interiors: null,
                Error: $"No {tiles.Columns}x{tiles.Rows} tile layout in this {image.Width}x{image.Height} image: " +
                    "its separator lines disagree with --tiles, or the tiles would be under one pixel."
            );
        }

        var interiors = rows.SelectMany((row, r) => columns.Select((column, c) => new TileInterior(
            Column: c,
            Row: r,
            Left: column.Start,
            Top: row.Start,
            Width: column.Length,
            Height: row.Length
        ))).ToList();
        return new TileLayout(interiors, Error: null);
    }

    /// <summary>Each tile's start and length along one axis, or null when the layout is not there.</summary>
    private static List<(double Start, double Length)>? Spans(
        IReadOnlyList<SeparatorRun> runs, int length, int count)
    {
        var pitch = (double)length / count;
        if (pitch < 1)
        {
            return null;
        }

        for (var other = 2; other <= Math.Min(MaxOtherCount, length / MinOtherPitch); other++)
        {
            if (count % other != 0 && Boundaries(runs, length, count: other)[1..^1].All(run => run is not null))
            {
                return null;
            }
        }

        var boundaries = Boundaries(runs, length, count);
        var inner = boundaries[1..^1];
        var found = inner.Count(run => run is not null);
        if (found > 0 && found < inner.Length)
        {
            return null;
        }

        // Without separators between tiles, a dark line at the image's edge is art, not a border.
        if (found == 0 && count > 1)
        {
            Array.Clear(boundaries);
        }

        return Enumerable.Range(start: 0, count).Select(i =>
        {
            var start = boundaries[i]?.End ?? i * pitch;
            var end = boundaries[i + 1]?.Start ?? (i + 1) * pitch;
            return (start, end - start);
        }).ToList();
    }

    /// <summary>The separator at each of the <c>count + 1</c> tile boundaries, or null where there is none.</summary>
    private static SeparatorRun?[] Boundaries(IReadOnlyList<SeparatorRun> runs, int length, int count)
    {
        var pitch = (double)length / count;
        var slack = Math.Max(pitch * PositionSlack, MinSlack);
        var widest = Math.Max(pitch * MaxWidth, MinMaxWidth);
        var narrow = runs.Where(run => run.End - run.Start <= widest).ToList();
        var boundaries = new SeparatorRun?[count + 1];
        boundaries[0] = narrow.FirstOrDefault(run => run.Start <= slack);
        boundaries[count] = narrow.LastOrDefault(run => run.End >= length - slack);
        for (var k = 1; k < count; k++)
        {
            boundaries[k] = narrow.FirstOrDefault(run => Math.Abs((run.Start + run.End) / 2.0 - k * pitch) <= slack);
        }

        return boundaries;
    }
}
