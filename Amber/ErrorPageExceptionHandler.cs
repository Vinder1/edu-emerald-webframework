using Emerald.Exceptions;
using EmeraldFramework.Services;

namespace Amber;

public class ErrorPageExceptionHandler(PageRenderer pageRenderer) : IExceptionHandler
{
    public async Task OnException(Emerald.AppContext appContext, Exception exception)
    {
        switch (exception)
        {
            case HttpException httpException:
                await OnHttpException(appContext, httpException);
                break;
            default:
                await View.RenderStaticHtmlFile(appContext, "error");
                Console.WriteLine(exception);
                break;
        }
    }

    private async Task OnHttpException(Emerald.AppContext appContext, HttpException exception)
    {
        var fileName = $"error-{exception.StatusCode.ToInt()}.html";

        await View.RenderDynamicHtmlFile(pageRenderer, appContext, fileName, "error-temp.html",
            new Dictionary<string, string>
            {
                { "ErrorDescription", $"Ошибка {exception.StatusCode.ToInt()}: {HttpCodeToMessage.GetFrom(exception.StatusCode)}" },
            },
        exception.StatusCode.ToInt());
    }
}
