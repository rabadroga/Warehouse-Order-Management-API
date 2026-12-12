using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace WarehouseAndOrderManagementAPI.Api.ErrorHandling;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService,
    IHostEnvironment hostEnvironment
) : IExceptionHandler
{
    public const int ClientClosedRequestStatusCode = 499;
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken ct
    )
    {
        switch (exception)
        {
            case OperationCanceledException when httpContext.RequestAborted.IsCancellationRequested:
                logger.LogInformation("Request was canceled by the client");
                httpContext.Response.StatusCode = ClientClosedRequestStatusCode;
                return true;

            case BadHttpRequestException badHttpRequest:
                logger.LogWarning(badHttpRequest, "Bad HTTP request");
                httpContext.Response.StatusCode = badHttpRequest.StatusCode;
                return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    Exception = exception,
                    ProblemDetails = new ProblemDetails
                    {
                        Status = badHttpRequest.StatusCode,
                        Detail = hostEnvironment.IsDevelopment() ? badHttpRequest.Message : null
                    }
                });

            default:
                logger.LogError(exception, "Unexpected server error");
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    Exception = exception,
                    ProblemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status500InternalServerError,
                        Title = "Unexpected error",
                        Detail = hostEnvironment.IsDevelopment() ? exception.Message : null
                    }
                });
        }
    }
}