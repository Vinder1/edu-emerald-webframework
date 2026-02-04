using Emerald.Controller;

namespace Amber.Controllers;

[Controller]
public class MainController
{
    [Controller.Get("home")]
    public async Task Main(Emerald.AppContext context)
    {
        //await View.RenderStaticHtmlFile(context, "main");
        // context.Response.Redirect("/");
        await View.RenderStaticHtmlFile(context, "amber");
    }

    [Controller.Get("")]
    public async Task Redirect(Emerald.AppContext context)
    {
        context.Response.Redirect("/home");
        await Task.CompletedTask;
    }
}
