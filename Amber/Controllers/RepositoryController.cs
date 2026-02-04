using Emerald;
using Emerald.Controller;
using Emerald.Exceptions;
using Amber.Services;
using EmeraldFramework.Controller;
using Amber.Dto;
using System.Text;
using Amber.Repositories;

namespace Amber.Controllers;

[Controller]
public class RepositoryController(DotnetProjectsRepository repository, DotnetProjectsExecutor executor, ProjectDbRepository dbRepository)
{
    [Controller.Get("api/repos")]
    [Authorized]
    public async Task GetRepositories(Emerald.AppContext context)
    {
        var userId = context.AuthInfo!.Id;
        context.SetResponseStatusCode(StatusCode.OK);
        await context.WriteJson(new
        {
            repos = repository.GetDirectoriesForUserInGivenDirectory(userId, "/"),
        });
    }

    [Controller.Get("api/zip")]
    [Authorized]
    public async Task GetZippedProject(Emerald.AppContext context)
    {
        var userId = context.AuthInfo!.Id;
        var path = context.Request.QueryString["path"];
        if (path == null)
        {
            context.SetResponseStatusCode(StatusCode.BadRequest400);
            return;
        }
        context.SetResponseStatusCode(StatusCode.OK);
        path = repository.GetContentPath(userId, path);
        await context.SendZipFileAsync(path);
    }

    [Controller.Post("api/project/new")]
    [Authorized]
    [RequireModel<NewProjectDto>]
    public async Task CreateRepository(Emerald.AppContext context)
    {
        var userId = context.AuthInfo!.Id;
        var info = (context.Model as NewProjectDto)!;
        var success = await executor.CreateNewProject(userId, info.Name);
        if (!success)
        {
            context.SetResponseStatusCode(StatusCode.BadRequest400);
            return;
        }

        var id = await dbRepository.CreateProjectAsync(info, userId,
            context.CancellationToken);

        if (id == null)
        {
            context.SetResponseStatusCode(StatusCode.BadRequest400);
            return;
        }

        context.SetResponseStatusCode(StatusCode.Created201);
    }

    [Controller.Delete("api/project/{str}/delete")]
    [Authorized]
    public async Task DeleteRepository(Emerald.AppContext context, string projectName)
    {
        var userId = context.AuthInfo!.Id;
        repository.DeleteDirectory(userId, "/" + projectName);

        var id = await dbRepository.DeleteProjectAsync(userId, projectName,
            context.CancellationToken);

        if (id == null)
        {
            context.SetResponseStatusCode(StatusCode.BadRequest400);
            return;
        }

        context.SetResponseStatusCode(StatusCode.OK);
    }

    [Controller.Post("api/project/{str}/run")]
    [Authorized]
    public async Task RunProject(Emerald.AppContext context, string projectName)
    {
        var userId = context.AuthInfo!.Id;

        context.Response.ContentType = "text/event-stream";
        context.Response.Headers.Add("Cache-Control", "no-cache");
        context.Response.Headers.Add("Connection", "keep-alive");
        context.Response.Headers.Add("Access-Control-Allow-Origin", "*");

        var output = new StringBuilder();
        Action<string> onOutput = (line) =>
        {
            lock (output)
            {
                Console.WriteLine(line);
                output.AppendLine($"data: {line}\n");
            }
        };

        Action<string> onError = (line) =>
        {
            lock (output)
            {
                Console.WriteLine(line);
                output.AppendLine($"data: [TRACE] {line}\n");
            }
        };

        bool ended = false;

        var timerTask = Task.Run(async () =>
        {
            while (!ended || output.Length > 0)
            {
                string data;
                lock (output)
                {
                    data = output.ToString();
                    output.Clear();
                }
                //Console.WriteLine(data);

                if (!string.IsNullOrEmpty(data))
                {
                    await context.SendSSE(data);
                }

                await Task.Delay(500);
            }
        });

        await executor.RunProject(userId, projectName, onOutput, onError);
        ended = true;
        await Task.Delay(500);

        //await timerTask;
        await context.SendSSE("data: [INFO] Проект завершён.\n\n");
    }
}
