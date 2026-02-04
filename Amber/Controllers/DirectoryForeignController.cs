using Emerald;
using Emerald.Controller;
using Emerald.Exceptions;
using Amber.Services;
using Amber.Repositories;
namespace Amber.Controllers;

[Controller]
public class DirectoryForeignController(DotnetProjectsRepository repository, ProjectDbRepository dbRepository)
{
    [Controller.Get("api/directory/{int}/{str}/content")]
    [Authorized]
    public async Task GetDirectoryContent(Emerald.AppContext context, int userId, string projectName)
    {
        var path = context.Request.QueryString["path"];
        if (path == null)
        {
            context.SetResponseStatusCode(StatusCode.BadRequest400);
            return;
        }
        var proj = await dbRepository.GetByIdAndNameAsync(projectName, userId, context.CancellationToken);
        if (proj == null || proj.IsPrivate)
        {
            context.SetResponseStatusCode(StatusCode.Forbidden403);
            return;
        }

        context.SetResponseStatusCode(StatusCode.OK);
        await context.WriteJson(new
        {
            directories = repository.GetDirectoriesForUserInGivenDirectory(userId, path),
            files = repository.GetFilesForUserInGivenDirectory(userId, path)
        });
    }
}
