namespace Beacon.TileMaker.Commands.Generation;

public sealed class RunGenerateWorkflow(ICodexGenerator generator, SnapMegatile snap)
{
    /// <summary>Stages the files, runs the generator, snaps and checks the size. The temporary folder is always removed.</summary>
    public async Task<GenerateOutcome> Execute(string prompt, ReferenceImage?[] references, Size size, Action<string> stageChanged, CancellationToken token)
    {
        string? directory = null;
        var stage = "Starting Codex";
        stageChanged(stage);
        try
        {
            directory = Directory.CreateTempSubdirectory("BeaconTileMaker-").FullName;
            var staged = ReferenceImage.Stage(directory, slots: references);
            await generator.Execute(
                directory,
                prompt,
                references: staged,
                size,
                started: () => stageChanged(stage = "Generating image"),
                token
            );
            var source = Path.Combine(path1: directory, path2: "source.png");
            if (!File.Exists(source)) throw new IOException("Codex did not deliver source.png.");
            stageChanged(stage = "Snapping pixels");
            var result = await Task.Run(
                function: () => snap.Execute(sourcePath: source, expected: size),
                cancellationToken: token
            );
            return GenerateOutcome.Succeeded(result);
        }
        catch (OperationCanceledException)
        {
            return GenerateOutcome.Cancel();
        }
        catch (Exception error)
        {
            return GenerateOutcome.Failed(stage, reason: error.Message);
        }
        finally
        {
            if (directory != null)
            {
                try { Directory.Delete(path: directory, recursive: true); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}
