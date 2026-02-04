using Emerald;
using Emerald.Controller;
using Emerald.Exceptions;
using EmeraldFramework.Controller;
using Amber.Dto;
using Amber.Services;

namespace Amber.Controllers;

[Controller]
public class FileController(DotnetProjectsRepository repository)
{
    [Controller.Get("api/file/content")]
    [Authorized]
    public async Task GetFileText(Emerald.AppContext context)
    {
        var userId = context.AuthInfo!.Id;
        var path = context.Request.QueryString["path"];
        if (path == null)
        {
            context.SetResponseStatusCode(StatusCode.BadRequest400);
            return;
        }
        context.SetResponseStatusCode(StatusCode.OK);
        await context.WritePlainText(repository.GetFileText(userId, path));
    }

    [Controller.Put("api/file/content")]
    [Authorized]
    public async Task SetFileText(Emerald.AppContext context)
    {
        var userId = context.AuthInfo!.Id;
        var path = context.Request.QueryString["path"];
        if (path == null)
        {
            context.SetResponseStatusCode(StatusCode.BadRequest400);
            return;
        }
        context.SetResponseStatusCode(StatusCode.BadRequest400);
        var text = await context.ReadPlainText();
        repository.SetFileText(userId, path, text);
        context.SetResponseStatusCode(StatusCode.OK);
    }

    [Controller.Put("api/file/new")]
    [Authorized]
    [RequireModel<CreateFileDto>]
    public async Task CreateFile(Emerald.AppContext context)
    {
        var userId = context.AuthInfo!.Id;
        var info = (context.Model as CreateFileDto)!;
        repository.CreateFile(userId, info.Path, info.Name);
        context.SetResponseStatusCode(StatusCode.OK);
        await Task.CompletedTask;
    }

    [Controller.Delete("api/file/delete")]
    [Authorized]
    public async Task DeleteFile(Emerald.AppContext context)
    {
        var userId = context.AuthInfo!.Id;
        var path = context.Request.QueryString["path"];
        if (path == null)
        {
            context.SetResponseStatusCode(StatusCode.BadRequest400);
            return;
        }
        repository.DeleteFile(userId, path);
        context.SetResponseStatusCode(StatusCode.OK);
        await Task.CompletedTask;
    }
}
