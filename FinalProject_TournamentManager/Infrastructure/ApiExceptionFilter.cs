using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class ApiExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        int status;
        string title;

        switch (context.Exception)
        {
            case UnauthorizedException:
                status = StatusCodes.Status401Unauthorized;
                title = "Unauthorized";
                break;
            case ForbiddenException:
                status = StatusCodes.Status403Forbidden;
                title = "Forbidden";
                break;
            case NotFoundException:
                status = StatusCodes.Status404NotFound;
                title = "Not found";
                break;
            case ConflictException:
                status = StatusCodes.Status409Conflict;
                title = "Conflict";
                break;
            case ArgumentException:
                status = StatusCodes.Status400BadRequest;
                title = "Invalid request";
                break;
            default:
                return; // unexpected errors stay 500
        }

        context.Result = new ObjectResult(new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = context.Exception.Message
        })
        { StatusCode = status };

        context.ExceptionHandled = true;
    }
}