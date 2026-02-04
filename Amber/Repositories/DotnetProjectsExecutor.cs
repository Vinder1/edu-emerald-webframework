using Amber.Dotnet;
using Amber.Entities;

namespace Amber.Services;

public class DotnetProjectsExecutor
{
    private DotnetCommandsExecutor Executor;
    private DockerCommandsExecutor DockerExecutor;

    public  DotnetProjectsExecutor(DotnetProjectsFileProvider provider, DockerEnabledProvider dockerEnabled,
        DotnetCommandsExecutor executor,
        DockerCommandsExecutor dockerExecutor)
    {
        Root = provider.GetDirectory();
        DockerCommandsExecutor.DockerEnabled = dockerEnabled.Enabled;
        Executor = executor;
        DockerExecutor = dockerExecutor;
    }

    private string Root;

    public async Task<bool> CreateNewProject(int user, string name)
    {
        var path = Path.Combine(Root, user.ToString(), name);
        if (Directory.Exists(path))
        {
            return false;
        }
        Directory.CreateDirectory(Path.Combine(Root, user.ToString()));
        
        var res = await Executor.CreateProjectAsync(name, Path.Combine(Root, user.ToString()));
        if (!res)
            return false;
        File.WriteAllText(Path.Combine(path, "Dockerfile"), DockerExecutor.CreateDockerfile(name));
        return true;
    }

    public async Task RunProject(int user, string name, Action<string> onOutput, Action<string> onError)
    {
        var path = Path.Combine(Root, user.ToString(), name);
        if (!Directory.Exists(path))
        {
            return;
        }
        ProjectSubs.SubscribeOnProject(path, onError);
        ProjectSubs.SubscribeOnProject(path, onOutput);
        await Executor.RunProjectAsync(path, name);
        ProjectSubs.UnSubscribeOnProject(path, onError);
        ProjectSubs.UnSubscribeOnProject(path, onOutput);
    }

    public async Task Subscribe(int user, string name, Action<string> onOutput, Action<string> onError)
    {
        var path = Path.Combine(Root, user.ToString(), name);
        if (!Directory.Exists(path))
        {
            return;
        }
        ProjectSubs.SubscribeOnProject(path, onError);
        ProjectSubs.SubscribeOnProject(path, onOutput);
        await Task.CompletedTask;
    }

    public async Task UnSubscribe(int user, string name, Action<string> onOutput, Action<string> onError)
    {
        var path = Path.Combine(Root, user.ToString(), name);
        if (!Directory.Exists(path))
        {
            return;
        }
        ProjectSubs.UnSubscribeOnProject(path, onError);
        ProjectSubs.UnSubscribeOnProject(path, onOutput);
        await Task.CompletedTask;
    }
}
