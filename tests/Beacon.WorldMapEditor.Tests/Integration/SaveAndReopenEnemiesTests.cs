namespace Beacon.WorldMapEditor.Tests.Integration;

/// <summary>Placed enemies through a save and a new launch of the editor, over a content folder of the tests' own.</summary>
public sealed class SaveAndReopenEnemiesTests : IDisposable
{
    private readonly string _content = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _content, recursive: true);

    private EditorState Reopen()
    {
        using var images = new WorldImages();
        var state = new EditorState();
        // Left over from a world open before.
        state.Enemies.Add(TestEditing.Enemy(type: "grub", x: 0, y: 0));
        state.SelectedEnemy = 0;
        state.EnemyDrag = new EnemyDrag(
            Index: 0,
            Start: new TileCoordinate(X: 0, Y: 0),
            Press: new TileCoordinate(X: 0, Y: 0),
            StartScreen: Point.Empty
        );
        TestEditing.Open(images).Execute(state, contentDirectory: _content);
        return state;
    }

    private IReadOnlyList<EnemySpawn> EnemiesIn(string region) =>
        new ReadRegionTileMap().Execute(File.ReadAllBytes(
            Path.Combine(_content, "World", "Regions", region + ".region")
        )).Enemies;

    [Fact]
    public void EnemiesAreSavedInTheFileOfTheRegionThatCoversThemAndComeBack()
    {
        TestContent.Write(_content, regions: """{ "regions": { "a": "0,0,20,20", "b": "20,0,20,20" } }""");
        var state = Reopen();
        Assert.Empty(state.Enemies);
        var inB = TestEditing.Enemy(type: "moth", x: 20, y: 0);
        var firstInA = TestEditing.Enemy(type: "moth", x: 19, y: 19);
        var secondInA = TestEditing.Enemy(type: "grub", x: 0, y: 0);
        state.Enemies.AddRange([inB, firstInA, TestEditing.Enemy(type: "grub", x: 40, y: 0), secondInA]);

        TestEditing.Save().Execute(state);

        Assert.Equal(expected: [firstInA, secondInA], actual: EnemiesIn("a"));
        Assert.Equal(expected: [inB], actual: EnemiesIn("b"));
        var reopened = Reopen();
        Assert.Equal(expected: [firstInA, secondInA, inB], actual: reopened.Enemies);
        Assert.False(reopened.Dirty);
    }

    [Fact]
    public void OpeningClearsTheSelectionAndAnyDrag()
    {
        TestContent.Write(_content, regions: """{ "regions": { "a": "0,0,20,20" } }""");

        var state = Reopen();

        Assert.Equal(expected: -1, actual: state.SelectedEnemy);
        Assert.Null(state.EnemyDrag);
    }

    [Fact]
    public void AnEnemyDraggedIntoAnotherRegionIsSavedOnlyThere()
    {
        TestContent.Write(_content, regions: """{ "regions": { "a": "0,0,20,20", "b": "20,0,20,20" } }""");
        var state = Reopen();
        state.Enemies.Add(TestEditing.Enemy(type: "grub", x: 5, y: 5));
        TestEditing.Save().Execute(state);
        var view = TestEditing.View();

        new BeginEnemyDrag(TestEditing.FindEnemy()).Execute(state, view, screen: new Point(x: 5, y: 5));
        new ContinueEnemyDrag().Execute(state, view, screen: new Point(x: 25, y: 7));
        TestEditing.Save().Execute(state);

        Assert.Empty(EnemiesIn("a"));
        Assert.Equal(expected: [TestEditing.Enemy(type: "grub", x: 25, y: 7)], actual: EnemiesIn("b"));
    }

    [Fact]
    public void AnEnemyIsSavedInARegionResizedToCoverIt()
    {
        TestContent.Write(_content, regions: """{ "regions": { "a": "0,0,20,20" } }""");
        var state = Reopen();
        var enemy = TestEditing.Enemy(type: "grub", x: 25, y: 5);
        state.Enemies.Add(enemy);
        TestEditing.Save().Execute(state);
        Assert.Empty(EnemiesIn("a"));

        state.Regions[0] = state.Regions[0] with { Bounds = new Rectangle(x: 10, y: 0, width: 20, height: 20) };
        TestEditing.Save().Execute(state);

        Assert.Equal(expected: [enemy], actual: EnemiesIn("a"));
    }

    [Fact]
    public void RefusesARegionFileWithAnEnemyTypeThatIsNotInEnemiesJson()
    {
        TestContent.Write(_content, regions: """{ "regions": { "a": "0,0,20,20" } }""");
        var state = Reopen();
        state.Enemies.Add(TestEditing.Enemy(type: "ghost", x: 1, y: 1));
        TestEditing.Save().Execute(state);

        var error = Assert.Throws<FormatException>(Reopen);

        Assert.Contains(expectedSubstring: "a.region", actualString: error.Message);
        Assert.Contains(expectedSubstring: "'ghost'", actualString: error.Message);
    }
}
