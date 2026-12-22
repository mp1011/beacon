namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class FindWorldEnemyTests
{
    private static EditorState State(params EnemySpawn[] enemies)
    {
        var state = new EditorState();
        state.Enemies.AddRange(enemies);
        return state;
    }

    [Theory]
    [InlineData(182, 142, 0)] // the corners of the sprite, which covers (180,140) to (228,180)
    [InlineData(226, 178, 0)]
    [InlineData(177, 160, -1)]
    [InlineData(231, 160, -1)]
    public void FindsAnEnemyAnywhereOnItsSprite(int x, int y, int expected)
    {
        using var images = TestEditing.EnemyImages();
        var state = State(TestEditing.Enemy(type: "grub", x: 12, y: 10));

        var index = TestEditing.FindEnemy(images)
            .Execute(state, TestEditing.View(scale: 16), screen: new Point(x, y));

        Assert.Equal(expected, actual: index);
    }

    [Fact]
    public void FindsAnEnemyWithoutArtAnywhereOnItsTile()
    {
        var state = State(TestEditing.Enemy(type: "artless", x: 50, y: 50));

        // The corner of the tile, farther than the grab distance from its centre.
        var index = TestEditing.FindEnemy()
            .Execute(state, TestEditing.View(scale: 64), screen: new Point(x: 50 * 64 + 2, y: 50 * 64 + 2));

        Assert.Equal(expected: 0, actual: index);
    }

    [Theory]
    [InlineData(204, 0)]
    [InlineData(212, 1)]
    public void OfOverlappingEnemiesFindsTheOneWhoseTileIsNearest(int x, int expected)
    {
        using var images = TestEditing.EnemyImages();
        // On neighbouring tiles, so that both points are on both sprites.
        var state = State(
            TestEditing.Enemy(type: "grub", x: 12, y: 10),
            TestEditing.Enemy(type: "grub", x: 13, y: 10)
        );

        var index = TestEditing.FindEnemy(images)
            .Execute(state, TestEditing.View(scale: 16), screen: new Point(x, y: 168));

        Assert.Equal(expected, actual: index);
    }

    [Fact]
    public void PrefersTheEnemyDrawnOnTopOfAStack()
    {
        var state = State(
            TestEditing.Enemy(type: "grub", x: 50, y: 50),
            TestEditing.Enemy(type: "moth", x: 50, y: 50)
        );

        var index = TestEditing.FindEnemy().Execute(state, TestEditing.View(), screen: new Point(x: 50, y: 50));

        Assert.Equal(expected: 1, actual: index);
    }
}
