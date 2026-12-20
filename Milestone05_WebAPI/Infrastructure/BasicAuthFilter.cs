using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class BasicAuthFilter : IAuthorizationFilter
{
    private readonly AuthService _auth;

    public BasicAuthFilter(AuthService auth)
    {
        _auth = auth;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        string header = context.HttpContext.Request.Headers.Authorization.ToString();

        if (header.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                string decoded = Encoding.UTF8.GetString(Convert.FromBase64String(header.Substring(6)));
                int separator = decoded.IndexOf(':');
                if (separator > 0)
                {
                    _auth.Login(decoded.Substring(0, separator), decoded.Substring(separator + 1));
                    return; // authenticated: the request continues
                }
            }
            catch (Exception ex) when (ex is FormatException || ex is ArgumentException)
            {
                // bad header or bad credentials: fall through to 401
            }
        }

        context.Result = new UnauthorizedResult();
    }
}