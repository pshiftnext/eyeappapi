using System.Diagnostics;
using EyeCamp.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.ExceptionHandling;

public sealed class BusinessExceptionHandler(ILogger<BusinessExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        if (exception is not BusinessException businessException)
        {
            return false;
        }

        var statusCode = businessException switch
        {
            BusinessNotFoundException => StatusCodes.Status404NotFound,
            BusinessConflictException => StatusCodes.Status409Conflict,
            BusinessForbiddenException => StatusCodes.Status403Forbidden,
            BusinessUnauthorizedException => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status400BadRequest,
        };

        var traceId = Activity.Current?.TraceId.ToString() ?? httpContext.TraceIdentifier;

        logger.LogInformation(
            "Handled business error {BusinessErrorCode} with status {StatusCode}; trace {TraceId}",
            businessException.Code,
            statusCode,
            traceId
        );

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = "Business rule could not be satisfied.",
            Detail = businessException.Message,
            Instance = httpContext.Request.Path,
        };
        problem.Extensions["code"] = businessException.Code;
        problem.Extensions["traceId"] = traceId;

        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/problem+json";
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

        return true;
    }
}
