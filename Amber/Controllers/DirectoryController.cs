using Emerald;
using Emerald.Controller;
using Emerald.Exceptions;
using Amber.Services;
using EmeraldFramework.Controller;
using Amber.Dto;

namespace Amber.Controllers;

[Controller]
public class DirectoryController(DotnetProjectsRepository repository)
{
    [Controller.Get("api/directory/content")]
    [Authorized]
    public async Task GetDirectoryContent(Emerald.AppContext context)
    {
        var userId = context.AuthInfo!.Id;
        var path = context.Request.QueryString["path"];
        if (path == null)
        {
            context.SetResponseStatusCode(StatusCode.BadRequest400);
            return;
        }
        context.SetResponseStatusCode(StatusCode.OK);
        await context.WriteJson(new
        {
            directories = repository.GetDirectoriesForUserInGivenDirectory(userId, path),
            files = repository.GetFilesForUserInGivenDirectory(userId, path)
        });
    }

    [Controller.Put("api/directory/new")]
    [Authorized]
    [RequireModel<CreateDirectoryDto>]
    public async Task CreateDirectory(Emerald.AppContext context)
    {
        var userId = context.AuthInfo!.Id;
        var info = (context.Model as CreateDirectoryDto)!;
        repository.CreateDirectory(userId, info.Path, info.Name);
        context.SetResponseStatusCode(StatusCode.OK);
        await Task.CompletedTask;
    }

    [Controller.Delete("api/directory/delete")]
    [Authorized]
    public async Task DeleteDirectory(Emerald.AppContext context)
    {
        var userId = context.AuthInfo!.Id;
        var path = context.Request.QueryString["path"];
        if (path == null)
        {
            context.SetResponseStatusCode(StatusCode.BadRequest400);
            return;
        }
        repository.DeleteDirectory(userId, path);
        context.SetResponseStatusCode(StatusCode.OK);
        await Task.CompletedTask;
    }
}
