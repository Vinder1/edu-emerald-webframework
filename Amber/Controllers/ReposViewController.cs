using Emerald.Controller;

namespace Amber.Controllers;

[Controller]
public class ReposViewController
{
    [Controller.Get("repo")]
    [Authorized(redirect: "/signup")]
    public async Task Repo(Emerald.AppContext context)
    {
        await View.RenderStaticHtmlFile(context, "repos");
    }

    [Controller.Get("{str}")]
    [Authorized(redirect: "/signup")]
    public async Task Editor(Emerald.AppContext context, string name)
    {
        await View.RenderStaticHtmlFile(context, "editor");
    }

    [Controller.Get("{int}/{str}")]
    [Authorized(redirect: "/signup")]
    public async Task OtherEditor(Emerald.AppContext context, int userId, string name)
    {
        await View.RenderStaticHtmlFile(context, "show");
    }
}
