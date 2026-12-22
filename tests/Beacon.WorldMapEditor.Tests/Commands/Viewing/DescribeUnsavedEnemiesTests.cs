namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public class DescribeUnsavedEnemiesTests
{
    [Theory]
    [InlineData(0, "")]
    [InlineData(1, "1 enemy is outside every region and will not be saved.")]
    [InlineData(2, "2 enemies are outside every region and will not be saved.")]
    public void CountsTheEnemiesOutsideEveryRegion(int outside, string expected)
    {
        var state = new EditorState();
        state.Regions.Add(TestEditing.Region(name: "a", x: 0, y: 0));
        state.Enemies.Add(TestEditing.Enemy(type: "grub", x: 1, y: 1));
        for (var i = 0; i < outside; i++)
        {
            // Just past the region's right edge, twice on one tile.
            state.Enemies.Add(TestEditing.Enemy(type: "grub", x: 20, y: 1));
        }

        Assert.Equal(expected, actual: new DescribeUnsavedEnemies().Execute(state));
    }
}
