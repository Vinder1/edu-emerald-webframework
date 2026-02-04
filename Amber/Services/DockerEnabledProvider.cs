using Emerald;
using Emerald.Exceptions;

namespace Amber.Services;

public class DockerEnabledProvider
{
    private readonly bool _enabled;
    public bool Enabled => _enabled;

    public DockerEnabledProvider(Configuration config)
    {
        if (config.TryGetString("DockerEnabled", out var s))
        {
            _enabled = s == "true";
        }
        else
        {
            throw new InitializationException("В config.json не найдена строка DockerEnabled");
        }
    }
}
