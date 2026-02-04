using Emerald.Controller;

namespace Amber.Controllers;

[Controller]
public class AmberController
{
    [Controller.Get("amber")]
    public async Task Main(Emerald.AppContext context)
    {
        // await View.RenderStaticHtmlFile(context, "amber");
        context.Response.Redirect("/");
        await Task.CompletedTask;
    }

    [Controller.Get("amberSignup")]
    public async Task AmberSignup(Emerald.AppContext context)
    {
        //await View.RenderStaticHtmlFile(context, "amberSignup");
        context.Response.Redirect("/signup");
        await Task.CompletedTask;
    }
}
