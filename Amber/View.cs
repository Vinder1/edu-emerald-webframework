using Emerald;
using EmeraldFramework.Services;

namespace Amber;

public static class View
{
    public static async Task RenderStaticHtmlFile(Emerald.AppContext context, string name)
    {
        await context.SendFile(Path.Combine("html", $"{name}.html"));
    }

    public static async Task RenderDynamicHtmlFile(PageRenderer pageRenderer, Emerald.AppContext context, string outputName,
        string templateName, Dictionary<string, string> parameters, int StatusCode = 200)
    {
        if (await TryRenderCached(pageRenderer, context, outputName))
        {
            context.Response.StatusCode = StatusCode;
            return;
        }

        RenderAndSave(pageRenderer, templateName, outputName, parameters);
        if (!await TryRenderCached(pageRenderer, context, outputName))
        {
            return;
        }
        context.Response.StatusCode = StatusCode;
    }

    public static async Task<bool> TryRenderCached(PageRenderer pageRenderer, Emerald.AppContext context, string fileName)
    {
        var path = pageRenderer.TryGetRendered(fileName);
        if (path != "")
        {
            await context.SendFile(path[("public" + Path.DirectorySeparatorChar).Length..]);
            return true;
        }
        return false;
    }

    public static void RenderAndSave(PageRenderer pageRenderer,
        string templateName, string outputName, Dictionary<string, string> parameters)
    {
        templateName = Path.Combine("public", "html", templateName);
        pageRenderer.RenderAndSavePage(templateName, outputName, parameters);
    }
}
