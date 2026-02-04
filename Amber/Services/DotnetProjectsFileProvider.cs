using Emerald;
using Emerald.Exceptions;

namespace Amber.Services;

public class DotnetProjectsFileProvider
{
    private readonly string _directory;

    public DotnetProjectsFileProvider(Configuration config)
    {
        if (config.TryGetString("UserDataDirectory", out var s))
        {
            _directory = s;
            if (!Directory.Exists(s))
            {
                Directory.CreateDirectory(s);
            }
        }
        else
        {
            throw new InitializationException("В config.json не найдена строка UserDataDirectory");
        }
    }

    public string GetDirectory()
    {
        return _directory;
    }
}
