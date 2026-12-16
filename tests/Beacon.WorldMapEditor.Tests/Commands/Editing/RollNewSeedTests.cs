namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public class RollNewSeedTests
{
    private sealed class FixedRandom(int value) : Random
    {
        public override int Next() => value;
    }

    [Fact]
    public void TakesTheSeedFromTheSourceAndMarksTheSettingsDirty()
    {
        using var images = new WorldImages();
        var state = TestEditing.State(images);
        var world = state.World;
        state.Rejected["seed"] = new RejectedEdit(Text: "x", Error: "not a number");

        new RollNewSeed(generateWorld: TestEditing.GenerateWorld(images), random: new FixedRandom(1234))
            .Execute(state, confirmErase: () => true);

        Assert.Equal(expected: TestWorlds.Settings() with { Seed = 1234 }, actual: state.Settings);
        Assert.NotSame(expected: world, actual: state.World);
        Assert.True(state.Dirty);
        Assert.Empty(state.Rejected);
    }

    [Fact]
    public void DecliningToLoseDrawnTilesKeepsTheSeed()
    {
        using var images = new WorldImages();
        var state = TestEditing.State(images);
        TestEditing.SetTile(images).Execute(state, tile: new TileCoordinate(X: 5, Y: -100), id: WorldTiles.Ground);

        new RollNewSeed(generateWorld: TestEditing.GenerateWorld(images), random: new FixedRandom(1234))
            .Execute(state, confirmErase: () => false);

        Assert.Equal(expected: TestWorlds.Settings(), actual: state.Settings);
        Assert.Single(state.Painted);
    }
}
