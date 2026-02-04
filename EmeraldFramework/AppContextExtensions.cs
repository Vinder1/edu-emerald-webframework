using System.Text;
using System.Text.Json;
using Emerald.Exceptions;

namespace Emerald;

public static class AppContextExtensions
{
    public static void SetResponseStatusCode(this AppContext appContext, StatusCode code)
    {
        appContext.Response.StatusCode = code.ToInt();
    }

    public static async Task SendFile(this AppContext appContext, string path)
    {
        await appContext.FileProvider!.SendFile(appContext, path);
    }

    public static async Task WritePlainText(this AppContext appContext, string text)
    {
        appContext.Response.ContentType = "text/plain; charset=utf-8";
        await appContext.Response.OutputStream.WriteAsync(Encoding.UTF8.GetBytes(text));
    }

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public static async Task<T?> ReadJson<T>(this AppContext appContext, CancellationToken ct)
    {
        using var stream = new StreamReader(appContext.Request.InputStream, appContext.Request.ContentEncoding);
        var body = await stream.ReadToEndAsync(ct);
        return string.IsNullOrWhiteSpace(body) ? default : JsonSerializer.Deserialize<T>(body, JsonOpts);
    }

    public static async Task<object?> ReadJson(this AppContext appContext, Type type, CancellationToken ct)
    {
        using var stream = new StreamReader(appContext.Request.InputStream, appContext.Request.ContentEncoding);
        var body = await stream.ReadToEndAsync(ct);
        return string.IsNullOrWhiteSpace(body) ? default : JsonSerializer.Deserialize(body, type, JsonOpts);
    }

    public static async Task<string> ReadPlainText(this AppContext context)
    {
        using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
        return await reader.ReadToEndAsync();
    }

    public static async Task WriteJson(this AppContext appContext, object obj)
    {
        var json = JsonSerializer.Serialize(obj, JsonOpts);
        var response = appContext.Response;
        response.ContentType = "application/json; charset=utf-8";
        await response.OutputStream.WriteAsync(Encoding.UTF8.GetBytes(json));
    }

    public static async Task SendSSE(this AppContext context, string data)
    {
        var buffer = Encoding.UTF8.GetBytes(data);
        await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
        await context.Response.OutputStream.FlushAsync();
    }

    public static HttpMethod GetHttpMethod(this AppContext appContext)
    {
        return appContext.Request.HttpMethod switch
        {
            "GET" => HttpMethod.GET,
            "POST" => HttpMethod.POST,
            "PUT" => HttpMethod.PUT,
            "DELETE" => HttpMethod.DELETE,
            "PATCH" => HttpMethod.PATCH,
            _ => throw new UnsupportedHttpMethodException(appContext.Request.HttpMethod),
        };
    }

    public static string? GetTokenFromHeader(this AppContext context)
    {
        var authHeader = context.Request.Headers["Authorization"];
        if (authHeader == null)
        {
            return null;
        }
        if (authHeader.StartsWith("Bearer "))
        {
            return authHeader["Bearer ".Length..].Trim();
        }
        return null;
    }

    public class UnsupportedHttpMethodException(string method) : Exception($"{method} is not supported") { }
}
