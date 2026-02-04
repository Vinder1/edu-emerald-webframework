using Emerald;
using Emerald.Controller;
using Emerald.Exceptions;
using Amber.Repositories;

namespace Amber.Controllers;

[Controller]
public class RepositoryEditController(ProjectDbRepository dbRepository)
{
    [Controller.Get("api/project/{str}/getInfo")]
    [Authorized]
    public async Task GetInfo(Emerald.AppContext context, string projectName)
    {
        var userId = context.AuthInfo!.Id;

        var project = await dbRepository.GetByIdAndNameAsync(projectName, userId, context.CancellationToken);

        if (project == null)
        {
            context.SetResponseStatusCode(StatusCode.BadRequest400);
            return;
        }

        context.SetResponseStatusCode(StatusCode.OK);
        await context.WriteJson(project);
    }

    [Controller.Post("api/project/{str}/isPrivate/{int}")]
    [Authorized]
    public async Task TogglePrivacy(Emerald.AppContext context, string projectName, int value)
    {
        var userId = context.AuthInfo!.Id;
        if (value != 1 && value != 0)
        {
            context.SetResponseStatusCode(StatusCode.BadRequest400);
            return;
        }

        var ans = await dbRepository.UpdatePublicity(userId, projectName, value==1,
            context.CancellationToken);

        if (!ans)
        {
            context.SetResponseStatusCode(StatusCode.BadRequest400);
            return;
        }

        context.SetResponseStatusCode(StatusCode.OK);
    }

    // [Controller.Post("api/project/{str}/move/{int}")]
    // [Authorized]
    // public async Task GiveProject(Emerald.AppContext context, string projectName, int newOwner)
    // {
    //     var userId = context.AuthInfo!.Id;
    //     var ans = await dbRepository.UpdatePublicity(userId, projectName, ,
    //         context.CancellationToken);

    //     if (!ans)
    //     {
    //         context.SetResponseStatusCode(StatusCode.BadRequest400);
    //         return;
    //     }

    //     context.SetResponseStatusCode(StatusCode.OK);
    // }
}
