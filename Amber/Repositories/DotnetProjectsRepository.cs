using Amber.Dotnet;

namespace Amber.Services;

public class DotnetProjectsRepository(DotnetProjectsFileProvider provider)
{
    private string Root = provider.GetDirectory();

    public string GetContentPath(int user, string entity)
    {
        return Path.Combine(Root, user.ToString(), entity[1..]);
    }

    public string[]? GetDirectoriesForUserInGivenDirectory(int user, string directory)
    {
        var path = Path.Combine(Root, user.ToString(), directory[1..]);
        if (!Directory.Exists(path))
        {
            return null;
        }
        var list = Directory.GetDirectories(path);
        ClearFromParentDirectory(list, path);
        return [.. list.Where(s => s != "bin" && s != "obj")];
    }

    public string[]? GetFilesForUserInGivenDirectory(int user, string directory)
    {
        var path = Path.Combine(Root, user.ToString(), directory[1..]);
        if (!Directory.Exists(path))
        {
            return null;
        }
        var list = Directory.GetFiles(path);
        ClearFromParentDirectory(list, path);
        return [.. list.Where(s => s != "Dockerfile")];
    }

    private void ClearFromParentDirectory(string[]? array, string path)
    {
        if (array == null) return;
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = array[i][(path.Length + 1)..];
        }
    }

    public string GetFileText(int user, string path)
    {
        path = Path.Combine(Root, user.ToString(), path[1..]);
        if (File.Exists(path))
        {
            return File.ReadAllText(path);
        }
        return "-";
    }

    public void SetFileText(int user, string path, string content)
    {
        path = Path.Combine(Root, user.ToString(), path[1..]);
        if (File.Exists(path))
        {
            File.WriteAllText(path, content);
        }
    }

    public void CreateFile(int user, string path, string name)
    {
        path = Path.Combine(Root, user.ToString(), path, name);
        if (File.Exists(path))
        {
            return;
        }
        File.WriteAllText(path, "//Type something here");
    }
    
    public void CreateDirectory(int user, string path, string name)
    {
        path = Path.Combine(Root, user.ToString(), path, name);
        if (Directory.Exists(path))
        {
            return;
        }
        Directory.CreateDirectory(path);
    }

    public void DeleteFile(int user, string path)
    {
        path = Path.Combine(Root, user.ToString(), path[1..]);
        if (!File.Exists(path))
        {
            return;
        }
        File.Delete(path);
    }

    public void DeleteDirectory(int user, string path)
    {
        path = Path.Combine(Root, user.ToString(), path[1..]);
        if (!Directory.Exists(path))
        {
            return;
        }
        Directory.Delete(path, true);
    }
}
