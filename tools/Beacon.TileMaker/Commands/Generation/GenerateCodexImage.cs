namespace Beacon.TileMaker.Commands.Generation;

public sealed class GenerateCodexImage : ICodexGenerator
{
    private string Executable()
    {
        var configured = Environment.GetEnvironmentVariable("BEACON_CODEX_EXE");
        if (!string.IsNullOrWhiteSpace(configured)) return configured;

        var paths = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (var directory in paths.Split(Path.PathSeparator))
        {
            var candidate = Path.Combine(path1: directory.Trim('"'), path2: "codex.exe");
            if (Path.IsPathFullyQualified(candidate) && File.Exists(candidate)) return candidate;
        }

        // Codex Desktop installs a native CLI alongside its app-server daemon.
        var releases = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            path2: ".codex/packages/app-server-daemon/releases"
        );
        if (Directory.Exists(releases))
        {
            var cli = Directory.EnumerateDirectories(releases)
                .OrderByDescending(Directory.GetLastWriteTimeUtc)
                .Select(directory => Path.Combine(path1: directory, path2: "bin/codex.exe"))
                .FirstOrDefault(File.Exists);
            if (cli != null) return cli;
        }
        throw new FileNotFoundException("Set BEACON_CODEX_EXE to the installed codex.exe or add it to PATH.");
    }

    public async Task Execute(string directory, string prompt, List<ReferenceImage> references, Size size, Action started, CancellationToken token)
    {
        var info = new ProcessStartInfo(Executable())
        {
            WorkingDirectory = directory,
            UseShellExecute = false,
            RedirectStandardInput = true,
            StandardInputEncoding = new System.Text.UTF8Encoding(false),
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        };
        foreach (var arg in new[] { "exec", "--ephemeral", "--skip-git-repo-check", "--sandbox", "workspace-write" })
            info.ArgumentList.Add(arg);
        foreach (var reference in references)
        {
            info.ArgumentList.Add("--image");
            info.ArgumentList.Add(reference.Path);
        }
        info.ArgumentList.Add("-");
        using var process = Process.Start(info) ?? throw new IOException("Could not start Codex.");
        using var registration = token.Register(() =>
        {
            try { if (!process.HasExited) process.Kill(entireProcessTree: true); }
            catch (InvalidOperationException) { }
        });
        started();
        var errors = process.StandardError.ReadToEndAsync();
        var output = process.StandardOutput.ReadToEndAsync();
        var instructions = $"Use image generation to create one seamless repeating pattern, {size.Width} by {size.Height} logical pixels, upscaled in that aspect ratio. Fill the canvas edge to edge with square pixel art. Opposite edges must match. No borders, gutters, text or grid lines. Save the generated PNG in the current working directory as source.png. Art direction below:\n{prompt}";
        if (references.Count > 0)
        {
            instructions += "\nUse the imagegen skill with these reference images in the listed order:";
            foreach (var reference in references)
                instructions += $"\n{reference.Path} — {reference.Instructions}";
        }
        await process.StandardInput.WriteLineAsync(instructions);
        process.StandardInput.Close();
        await process.WaitForExitAsync(token);
        var error = await errors;
        var reply = await output;
        if (process.ExitCode != 0 || !File.Exists(Path.Combine(path1: directory, path2: "source.png")))
        {
            var detail = string.IsNullOrWhiteSpace(reply) ? error.Trim() : reply.Trim();
            throw new IOException($"Codex did not deliver source.png (exit {process.ExitCode}). {detail[^Math.Min(val1: 450, val2: detail.Length)..]}");
        }
    }
}
