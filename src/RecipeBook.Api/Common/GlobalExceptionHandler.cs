using System.Threading;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace RecipeBook.Api.Common;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        System.Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is BadHttpRequestException badRequest)
        {
            await WriteProblem(httpContext, badRequest.StatusCode, "Bad Request",
                "The request could not be read.", cancellationToken);

            return true;
        }

        if (exception is DbUpdateConcurrencyException)
        {
            await WriteProblem(httpContext, StatusCodes.Status409Conflict, "Conflict",
                "The item was changed by another request. Try again.", cancellationToken);

            return true;
        }

        logger.LogError(exception, "Unhandled exception for {Method} {Path}",
            httpContext.Request.Method, httpContext.Request.Path);

        await WriteProblem(httpContext, StatusCodes.Status500InternalServerError, "Server Error",
            "An unexpected error occurred.", cancellationToken);

        return true;
    }

    private static Task WriteProblem(
        HttpContext httpContext, int statusCode, string title, string detail, CancellationToken cancellationToken)
    {
        httpContext.Response.StatusCode = statusCode;

        return httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = statusCode, Title = title, Detail = detail },
            options: null,
            contentType: "application/problem+json",
            cancellationToken);
    }
}
