namespace Beacon.PixelSnap.Models.Grid;

/// <summary>
/// How strongly the image changes across each boundary along one axis. <c>Values[i]</c> is the boundary between
/// source column (or row) <c>i - 1</c> and <c>i</c>; <c>Values[0]</c> is 0. <see cref="Mean"/> is the mean over the
/// real boundaries, <c>Values[1..]</c>.
/// </summary>
public sealed record EdgeProfile(double[] Values, double Mean);
