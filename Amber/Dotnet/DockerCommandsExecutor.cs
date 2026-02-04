using System.Diagnostics;
using System.Reflection;
using Amber.Entities;

namespace Amber.Dotnet;

public class DockerCommandsExecutor
{
    public static bool DockerEnabled { get; set; }

    public async Task<bool> IsDockerReadyAsync()
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "docker",
                Arguments = "--version",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process == null)
            {
                Console.WriteLine("- Docker не установлен или не найден в PATH.");
                return false;
            }

            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                Console.WriteLine("- Docker CLI вернул ошибку.");
                return false;
            }

            string output = await process.StandardOutput.ReadToEndAsync();
            Console.WriteLine($"- Docker версия: {output.Trim()}");

            // Проверяем, запущен ли демон
            startInfo.Arguments = "info";
            using var infoProcess = Process.Start(startInfo);
            if (infoProcess == null)
            {
                Console.WriteLine("- Не удалось запустить 'docker info'.");
                return false;
            }

            await infoProcess.WaitForExitAsync();

            if (infoProcess.ExitCode != 0)
            {
                string error = await infoProcess.StandardError.ReadToEndAsync();
                Console.WriteLine($"- Docker не запущен или недоступен: {error}");
                return false;
            }

            Console.WriteLine("- Docker запущен и готов к работе.");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"- Ошибка при проверке Docker: {ex.Message}");
            return false;
        }
    }

    public async Task BuildDockerFile(
        string imageName,
        string projectDirectory)
    {
        //Console.WriteLine("Собираю Docker-образ...");
        var buildStartInfo = new ProcessStartInfo
        {
            FileName = "docker",
            Arguments = $"build -t {imageName} .",
            WorkingDirectory = projectDirectory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var buildProcess = Process.Start(buildStartInfo);
        if (buildProcess == null)
        {
            throw new Exception("Не удалось запустить процесс docker build.");
        }

        // var outputTask = buildProcess.StandardOutput.ReadToEndAsync();
        // var errorTask = buildProcess.StandardError.ReadToEndAsync();
        var outputTask = Task.Run(async () =>
        {
            string? line;
            while ((line = await buildProcess.StandardOutput.ReadLineAsync()) != null)
            {
                //Console.WriteLine(line);
                //onOutputReceived?.Invoke(line);
                ProjectSubs.Invoke(projectDirectory, line);
            }
        });

        var errorTask = Task.Run(async () =>
        {
            string? line;
            while ((line = await buildProcess.StandardError.ReadLineAsync()) != null)
            {
                //Console.WriteLine(line);
                ProjectSubs.Invoke(projectDirectory, line);
            }
        });

        // Таймаут
        var timeoutTask = Task.Delay(TimeSpan.FromSeconds(120));
        var exitTask = buildProcess.WaitForExitAsync();

        var completedTask = await Task.WhenAny(exitTask, timeoutTask);

        if (completedTask == timeoutTask)
        {
            try
            {
                if (!buildProcess.HasExited)
                {
                    buildProcess.Kill();
                }
            }
            catch (InvalidOperationException)
            {
                // Процесс уже завершился
            }

            throw new TimeoutException($"Сборка Docker-образа превысила таймаут 120 секунд.");
        }

        await Task.WhenAll(outputTask, errorTask);

        // await buildProcess!.WaitForExitAsync();

        if (buildProcess.ExitCode != 0)
        {
            throw new Exception("Ошибка при сборке Docker-образа.");
        }
    }

    public async Task RunProjectInDockerAsync(
        string projectDirectory,
        string imageName,
        int timeoutSeconds = 10)
    {
        var fullPath = Path.GetFullPath(projectDirectory);
        var dockerRunCommand = $"run --rm --network none --memory 100m --cpus 0.5 {imageName}";

        var startInfo = new ProcessStartInfo
        {
            FileName = "docker",
            Arguments = dockerRunCommand,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = Process.Start(startInfo);
        if (process == null)
        {
            ProjectSubs.Invoke(projectDirectory, "Ошибка: не удалось запустить Docker.");
            return;
        }

        var outputTask = Task.Run(async () =>
        {
            string? line;
            while ((line = await process.StandardOutput.ReadLineAsync()) != null)
            {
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
        var timeoutTask = Task.Delay(TimeSpan.FromSeconds(timeoutSeconds), timeoutCts.Token);

        var completedTask = await Task.WhenAny(process.WaitForExitAsync(), timeoutTask);

        if (completedTask == timeoutTask)
        {
            try
            {
                if (!process.HasExited)
                {
                    // Убиваем контейнер
                    // var killInfo = new ProcessStartInfo
                    // {
                    //     FileName = "docker",
                    //     Arguments = $"kill $(docker ps -q -f ancestor={imageName})",
                    //     UseShellExecute = false,
                    //     CreateNoWindow = true
                    // };
                    // using var killProcess = Process.Start(killInfo);
                    // await killProcess?.WaitForExitAsync()!;
                    process.Kill();
                    ProjectSubs.Invoke(projectDirectory, "[TIMEOUT] Контейнер убит по таймауту.");
                }
            }
            catch (Exception ex)
            {
                ProjectSubs.Invoke(projectDirectory, $"Ошибка при убийстве контейнера: {ex.Message}");
            }
        }
        else
        {
            timeoutCts.Cancel();
        }

        await process.WaitForExitAsync();
        await Task.WhenAll(outputTask, errorTask);
    }

    public string CreateDockerfile(string projectName)
    {
        return
$"""
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Копируем только .csproj файлы (это кешируется)
COPY *.csproj ./
RUN dotnet restore

# Копируем файлы проекта
COPY . .

# Публикуем приложение
RUN dotnet publish -c Release -o out

# Финальный образ
FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app/out .

# Точка входа
ENTRYPOINT ["dotnet", "{projectName}.dll"]
""";
    }
}
