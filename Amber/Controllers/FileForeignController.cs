using Emerald;
using Emerald.Controller;
using Emerald.Exceptions;
using Amber.Services;
using Amber.Repositories;
using System.Text;

namespace Amber.Controllers;

[Controller]
public class FileForeignController(DotnetProjectsRepository repository, DotnetProjectsExecutor executor, ProjectDbRepository dbRepository)
{
    [Controller.Get("api/file/{int}/{str}/content")]
    [Authorized]
    public async Task GetFileText(Emerald.AppContext context, int userId, string projectName)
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
        await context.WritePlainText(repository.GetFileText(userId, path));
    }

    [Controller.Post("api/project/{int}/{str}/show")]
    [Authorized]
    public async Task Hook(Emerald.AppContext context, int userId, string projectName)
    {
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
                output.AppendLine($"data: [ERR] {line}\n");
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

                if (!string.IsNullOrEmpty(data))
                {
                    await context.SendSSE(data);
                }

                await Task.Delay(500);
            }
        });

        await executor.Subscribe(userId, projectName, onOutput, onError);
        Console.WriteLine("Hook set!");

        await Task.Delay(600_000);

        await executor.UnSubscribe(userId, projectName, onOutput, onError);

        //await timerTask;
        await context.SendSSE("data: [INFO] Проект завершён.\n\n");
    }
}
