using System.Diagnostics;
using Amber.Entities;

namespace Amber.Dotnet;

public class DotnetCommandsExecutor(DockerCommandsExecutor dockerExecutor)
{
    public async Task<bool> CreateProjectAsync(string name, string path)
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = $"new console -n {name} -o {name} --framework net8.0",
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = path
            };

            using var process = Process.Start(startInfo);
            if (process == null)
            {
                return false;
            }

            await process.WaitForExitAsync();
            return process.ExitCode == 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return false;
        }
    }

    private bool? isDockerEnabled = null;
    public async Task RunProjectAsync(string projectDirectory, string projectName)
    {
        isDockerEnabled ??= DockerCommandsExecutor.DockerEnabled 
            && await dockerExecutor.IsDockerReadyAsync();
        if (isDockerEnabled.Value)
        {
            var imageName = $"{projectName.ToLowerInvariant()}-{Guid.NewGuid()}";
            Console.WriteLine(imageName);
            await dockerExecutor.BuildDockerFile(imageName, projectDirectory);
            await dockerExecutor.RunProjectInDockerAsync(projectDirectory, imageName);
        } 
        else
        {
            Console.WriteLine("- Docker disabled! Running without it");
            await RunProjectWithoutDockerAsync(projectDirectory);
        }
    }

    public async Task RunProjectWithoutDockerAsync(string projectDirectory)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = "run",
            WorkingDirectory = projectDirectory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = Process.Start(startInfo);
        if (process == null)
        {
            return;
        }

        var outputTask = Task.Run(async () =>
        {
            string? line;
            while ((line = await process.StandardOutput.ReadLineAsync()) != null)
            {
                //onOutputReceived?.Invoke(line);
                ProjectSubs.Invoke(projectDirectory, line);
            }
        });

        var errorTask = Task.Run(async () =>
        {
            string? line;
            while ((line = await process.StandardError.ReadLineAsync()) != null)
            {
                ProjectSubs.Invoke(projectDirectory, line);
            }
        });

        var timeoutCts = new CancellationTokenSource();
        var timeoutTask = Task.Delay(TimeSpan.FromSeconds(10), timeoutCts.Token);

        var completedTask = await Task.WhenAny(process.WaitForExitAsync(), timeoutTask);

        if (completedTask == timeoutTask)
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill();
                    ProjectSubs.Invoke(projectDirectory, "[TIMEOUT] Процесс убит по таймауту.");
                }
            }
            catch (InvalidOperationException)
            {
            }
        }
        else
        {
            timeoutCts.Cancel();
        }

        await process.WaitForExitAsync();
        await Task.WhenAll(outputTask, errorTask);
        //Console.WriteLine($"Процесс завершён с кодом: {process.ExitCode}");
    }
}
