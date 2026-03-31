using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace Ilanga.InformationSystem.Api.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var @string = new StringBuilder();
            @string.Append(exception);
            var problem = new ProblemDetails
            {
                Title = $"An unexpected error occurred. Try again, if the issue persist contact the support team on @dev@ilanga-is.co.za",
                Status = StatusCodes.Status500InternalServerError,
                Detail = @string.ToString(),
                Instance = httpContext.Request.Path,
            };
            problem.Extensions["traceId"] = httpContext.TraceIdentifier;
            problem.Extensions["exception"] = exception.GetType().Name;
            httpContext.Response.StatusCode = problem.Status!.Value;
            httpContext.Response.ContentType = "application/problem+json";
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;
        }
    }
}
