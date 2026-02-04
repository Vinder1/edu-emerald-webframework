using System.IO.Compression;

namespace Amber;

public static class AppContextZipFileExtension
{
    public static async Task SendZipFileAsync(this Emerald.AppContext context, string projectPath)
    {
        var response = context.Response;
        response.ContentType = "application/zip";
        response.Headers.Add("Content-Disposition", $"attachment; filename=\"{Path.GetFileName(projectPath)}.zip\"");

        using var zipMemoryStream = new MemoryStream();

        // Создаём ZIP-архив в памяти
        using (var archive = new ZipArchive(zipMemoryStream, ZipArchiveMode.Create, true))
        {
            var rootDir = new DirectoryInfo(projectPath);
            var basePathLength = rootDir.Parent?.FullName.Length ?? rootDir.FullName.Length;

            foreach (var file in rootDir.GetFiles("*", SearchOption.AllDirectories))
            {
                // Пропускаем bin/obj и другие ненужные папки
                if (IsPathIgnored(file.FullName))
                    continue;

                // Убираем лишнюю часть пути
                var entryName = file.FullName.Substring(basePathLength).TrimStart(Path.DirectorySeparatorChar);
                var entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);

                using var entryStream = entry.Open();
                using var fileStream = file.OpenRead();
                await fileStream.CopyToAsync(entryStream);
            }
        }

        // Отправляем ZIP-архив
        response.ContentLength64 = zipMemoryStream.Length;
        zipMemoryStream.Seek(0, SeekOrigin.Begin);
        await zipMemoryStream.CopyToAsync(response.OutputStream);
        response.Close();
    }

    // Вспомогательный метод для фильтрации файлов
    public static bool IsPathIgnored(string fullPath)
    {
        var relativePath = Path.GetRelativePath(Directory.GetCurrentDirectory(), fullPath).ToLowerInvariant();
        var segments = relativePath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        foreach (var segment in segments)
        {
            if (segment == "bin" || segment == "obj" || segment.StartsWith("."))
            {
                return true;
            }
        }

        return false;
    }
}