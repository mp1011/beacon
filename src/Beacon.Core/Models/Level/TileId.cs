namespace Beacon.Core.Models.Level;

/// <summary>
/// The packing of a tile number: <c>slot * <see cref="SlotSize"/> + cell</c>, where the cell is the id in its
/// <see cref="TileSheet"/> (1 to 676, 0 is empty) and the slot picks the sheet from a list the owner of the tiles keeps.
/// Slot 0 leaves a number as the cell, so tiles of the first sheet keep their meaning. Nothing else does this arithmetic.
/// </summary>
public static class TileId
{
    public const int SlotSize = 1024;

    /// <summary>The most sheets a list can hold, as a tile number is a u16 in files.</summary>
    public const int MaxSlots = 64;

    public static int Slot(int id) => id / SlotSize;

    public static int Cell(int id) => id % SlotSize;

    public static int Pack(int slot, int cell) => slot * SlotSize + cell;
}
