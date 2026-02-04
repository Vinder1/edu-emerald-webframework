using Emerald;
using Emerald.Middleware;
using Amber.Services;

namespace Amber.Middleware;

public class AuthenticationMiddleware(JwtAuth Auth) : IMiddleware
{
    public IMiddleware? Next { set; get; }

    public async Task InvokeAsync(Emerald.AppContext context)
    {
        TryGetUserData(context);
        if (Next == null)
            return;
        await Next.InvokeAsync(context);
    }

    private void TryGetUserData(Emerald.AppContext context)
    {
        var res = Auth.ValidateJwtToken(context.GetTokenFromHeader());
        if (res != null)
        {
            context.AuthInfo = res;
            return;
        }
        var refreshToken = context.Request.Cookies["refreshToken"];

        if (refreshToken == null || string.IsNullOrEmpty(refreshToken.Value))
        {
            return;
        }
        
        var rt = refreshToken.Value;

        var info = Auth.ValidateRefreshToken(ref rt);
        if (rt != refreshToken.Value)
        {
            context.Response.Cookies.Add(new System.Net.Cookie("refreshToken", rt)
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddDays(14),
                Path="/"
            });
        }
        if (info != null)
        {
            context.AuthInfo = info;
            return;
        }
    }
}
