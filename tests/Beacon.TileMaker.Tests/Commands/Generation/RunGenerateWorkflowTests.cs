namespace Beacon.TileMaker.Tests.Commands.Generation;

public class RunGenerateWorkflowTests
{
    private static readonly Size Expected = new(width: 32, height: 16);

    private sealed class FakeGenerator(Func<string, Task> run) : ICodexGenerator
    {
        public string? Directory { get; private set; }

        public Task Execute(string directory, string prompt, List<ReferenceImage> references, Size size, Action started, CancellationToken token)
        {
            Directory = directory;
            started();
            return run(directory);
        }
    }

    private static Task WriteSource(string directory, int width, int height)
    {
        using var source = new Bitmap(width, height);
        using (var graphics = Graphics.FromImage(source)) graphics.Clear(Color.Red);
        source.Save(
            filename: Path.Combine(path1: directory, path2: "source.png"),
            format: System.Drawing.Imaging.ImageFormat.Png
        );
        return Task.CompletedTask;
    }

    private static async Task<(GenerateOutcome Outcome, FakeGenerator Generator, List<string> Stages)> Run(Func<string, Task> run, CancellationToken token = default)
    {
        using var provider = new ServiceCollection().AddTileMaker().BuildServiceProvider();
        var generator = new FakeGenerator(run);
        var workflow = new RunGenerateWorkflow(generator, snap: provider.GetRequiredService<SnapMegatile>());
        var stages = new List<string>();
        var outcome = await workflow.Execute(
            prompt: "grass",
            references: new ReferenceImage?[ReferenceImage.Capacity],
            size: Expected,
            stageChanged: stages.Add,
            token
        );
        return (outcome, generator, stages);
    }

    [Fact]
    public async Task PublishesTheSnappedImageOnSuccess()
    {
        var (outcome, generator, _) = await Run(run: directory => WriteSource(directory, width: 64, height: 32));
        using var image = outcome.Image;
        Assert.NotNull(image);
        Assert.Equal(Expected, actual: image.Size);
        Assert.Null(outcome.Failure);
        Assert.False(Directory.Exists(generator.Directory));
    }

    [Fact]
    public async Task NamesTheStageWhenSourceIsMissing()
    {
        var (outcome, generator, _) = await Run(run: _ => Task.CompletedTask);
        Assert.Null(outcome.Image);
        Assert.Contains(expectedSubstring: "Generating image failed", actualString: outcome.Failure);
        Assert.False(Directory.Exists(generator.Directory));
    }

    [Fact]
    public async Task NamesTheStageWhenTheSourceCannotBeSnapped()
    {
        var (outcome, generator, _) = await Run(run: directory =>
        {
            File.WriteAllText(path: Path.Combine(path1: directory, path2: "source.png"), contents: "not an image");
            return Task.CompletedTask;
        });
        Assert.Null(outcome.Image);
        Assert.Contains(expectedSubstring: "Snapping pixels failed", actualString: outcome.Failure);
        Assert.False(Directory.Exists(generator.Directory));
    }

    [Fact]
    public async Task ACancelledRunKeepsThePreviousImage()
    {
        using var cancel = new CancellationTokenSource();
        var (outcome, generator, _) = await Run(
            run: _ =>
            {
                cancel.Cancel();
                throw new OperationCanceledException(cancel.Token);
            },
            cancel.Token
        );
        Assert.True(outcome.Cancelled);
        Assert.Null(outcome.Image);
        Assert.Null(outcome.Failure);
        Assert.False(Directory.Exists(generator.Directory));
    }
}
