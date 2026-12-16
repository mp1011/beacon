namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class ApplySettingEditTests : IDisposable
{
    private readonly WorldImages _images = new();
    private readonly EditorState _state;
    private readonly ApplySettingEdit _apply;

    public ApplySettingEditTests()
    {
        _state = TestEditing.State(_images);
        _apply = new ApplySettingEdit(
            validate: new ValidateWorldGenerationSettings(),
            generateWorld: TestEditing.GenerateWorld(_images)
        );
    }

    public void Dispose() => _images.Dispose();

    private void Edit(string name, string text) => _apply.Execute(
        _state,
        field: TestEditing.Field(name),
        text,
        confirmErase: () => true
    );

    [Fact]
    public void AValidEditChangesTheSettingsAndWorldAndMarksThemDirty()
    {
        Edit(name: "width", text: "200");

        Assert.Equal(expected: TestWorlds.Settings() with { Width = 200 }, actual: _state.Settings);
        Assert.Equal(expected: 200, actual: _state.World!.Width);
        Assert.True(_state.Dirty);
        Assert.Empty(_state.Rejected);
    }

    [Fact]
    public void TheSameValueChangesNothing()
    {
        var world = _state.World;

        Edit(name: "width", text: TestEditing.Field("width").Text(TestWorlds.Settings()));

        Assert.Same(expected: world, actual: _state.World);
        Assert.False(_state.Dirty);
    }

    [Theory]
    [InlineData("mountainWidthMin", "121")]
    [InlineData("width", "")]
    [InlineData("width", "-")]
    [InlineData("width", "1.5")]
    [InlineData("peakSharpness", "NaN")]
    [InlineData("width", "99999999999")]
    public void AnInvalidEditIsReportedAndChangesNothing(string name, string text)
    {
        var world = _state.World;

        Edit(name, text);

        Assert.Equal(expected: TestWorlds.Settings(), actual: _state.Settings);
        Assert.Same(expected: world, actual: _state.World);
        Assert.False(_state.Dirty);
        var rejected = Assert.Single(_state.Rejected);
        Assert.Equal(expected: name, actual: rejected.Key);
        Assert.Equal(expected: text, actual: rejected.Value.Text);
        Assert.NotEmpty(rejected.Value.Error);
    }

    [Fact]
    public void CorrectingTheFieldClearsItsError()
    {
        Edit(name: "width", text: "");

        Edit(name: "width", text: "200");

        Assert.Empty(_state.Rejected);
        Assert.Equal(expected: 200, actual: _state.Settings!.Width);
    }

    /// <summary>Raising a minimum past its maximum and then the maximum gives both.</summary>
    [Fact]
    public void ARejectedEditAppliesOnceAnotherMakesItValid()
    {
        Edit(name: "mountainWidthMin", text: "200");
        Edit(name: "mountainWidthMax", text: "300");

        Assert.Equal(
            expected: TestWorlds.Settings() with { MountainWidthMin = 200, MountainWidthMax = 300 },
            actual: _state.Settings
        );
        Assert.Empty(_state.Rejected);
    }

    [Fact]
    public void AnUnrelatedRejectedEditDoesNotBlockOthers()
    {
        Edit(name: "width", text: "0");
        Edit(name: "mountainWidthMin", text: "200");
        Edit(name: "mountainWidthMax", text: "300");

        Assert.Equal(expected: TestWorlds.Settings().Width, actual: _state.Settings!.Width);
        Assert.Equal(expected: 200, actual: _state.Settings.MountainWidthMin);
        Assert.Equal(expected: 300, actual: _state.Settings.MountainWidthMax);
        Assert.Equal(expected: ["width"], actual: _state.Rejected.Keys);
    }

    private void Paint() => TestEditing.SetTile(_images)
        .Execute(_state, tile: new TileCoordinate(X: 5, Y: -100), id: WorldTiles.Ground);

    [Fact]
    public void DecliningToLoseDrawnTilesChangesNothing()
    {
        Paint();
        var world = _state.World;

        _apply.Execute(_state, field: TestEditing.Field("width"), text: "200", confirmErase: () => false);

        Assert.Equal(expected: TestWorlds.Settings(), actual: _state.Settings);
        Assert.Same(expected: world, actual: _state.World);
        Assert.Single(_state.Painted);
        Assert.Empty(_state.Rejected);
    }

    [Fact]
    public void ConfirmingRebuildsTheWorldWithoutTheDrawnTiles()
    {
        Paint();

        Edit(name: "width", text: "200");

        Assert.Equal(expected: 200, actual: _state.World!.Width);
        Assert.Empty(_state.Painted);
    }

    [Theory]
    [InlineData(false, "200")]
    [InlineData(true, "")]
    public void DoesNotAskWithNothingDrawnOrNothingToChange(bool painted, string text)
    {
        if (painted)
        {
            Paint();
        }

        var asked = false;

        _apply.Execute(_state, field: TestEditing.Field("width"), text, confirmErase: () => asked = true);

        Assert.False(asked);
    }
}
