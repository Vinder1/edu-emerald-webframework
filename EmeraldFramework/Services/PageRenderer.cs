using System.Text;
using Emerald;
using Emerald.Exceptions;
using Emerald.Services.Logging;

namespace EmeraldFramework.Services;

public class PageRenderer
{
    private readonly string _repository;
    private ILogger? _logger;

    public PageRenderer(Configuration config, ILogger logger) : this(config)
    {
        _logger = logger;
    }

    public PageRenderer(Configuration config)
    {
        if (config.TryGetString("PageRenderWorkingDirectory", out var s))
        {
            _repository = s;
            if (!Directory.Exists(_repository))
            {
                Directory.CreateDirectory(_repository);
            }
        }
        else
        {
            throw new InitializationException("В config.json не найдена строка PageRenderWorkingDirectory");
        }
    }

    /// <summary>
    /// Try find cached rendered file with given name
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns> path to this file for StaticFileProvider</returns>
    public string TryGetRendered(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);

        string fullPath = Path.Combine(_repository, fileName);
        if (!File.Exists(fullPath))
        {
            _logger?.Write($"File {fullPath} not found");
            return "";
        }
        return fullPath;
    }

    public void RenderAndSavePage(string templateName, string outputName, Dictionary<string, string> parameters)
    {
        ArgumentException.ThrowIfNullOrEmpty(templateName);
        ArgumentException.ThrowIfNullOrEmpty(outputName);
        ArgumentNullException.ThrowIfNull(parameters);
        outputName = _repository + outputName;

        string templateContent;
        try
        {
            templateContent = File.ReadAllText(templateName, Encoding.UTF8);
        }
        catch
        {
            _logger?.Write("Failed loading template");
            throw;
        }

        var result = ReplaceTemplateParameters(templateContent, parameters);
        try
        {
            WriteStringBuilderToFile(result, outputName);
        }
        catch
        {
            _logger?.Write("Failed rendering page");
            throw;
        }
    }

    private static StringBuilder ReplaceTemplateParameters(string template, Dictionary<string, string> parameters)
    {
        StringBuilder result = new(template);
        foreach (var param in parameters)
        {
            string key = $"{{{{{param.Key}}}}}"; // {{ключ}}
            result.Replace(key, param.Value);
        }
        return result;
    }

    /// <summary>
    /// It`s not really needed cause all the files will be quite small, but I just wanted to make it like that
    /// </summary>
    public static void WriteStringBuilderToFile(StringBuilder sb, string filePath)
    {
        using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 4096);
        using var writer = new StreamWriter(fileStream, Encoding.UTF8);

        foreach (var chunk in sb.GetChunks())
        {
            writer.Write(chunk.Span);
        }
    }
}
