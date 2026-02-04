using Emerald.Controller;

namespace Amber.Controllers;

[Controller]
public class AdminController
{
    [Controller.Get("admin")]
    [Authorized(role: "admin")]
    public async Task AdminPage(Emerald.AppContext context)
    {
        await View.RenderStaticHtmlFile(context, "admin");
    }
}