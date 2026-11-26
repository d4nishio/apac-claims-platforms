using Microsoft.AspNetCore.Diagnostics;

namespace ClaimsPlatform.Api.Errors;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ApiException apiException)
        {
            return false;
        }

        logger.LogWarning("API request failed with status {StatusCode}: {Message}", apiException.StatusCode, apiException.Message);

        httpContext.Response.StatusCode = apiException.StatusCode;
        await httpContext.Response.WriteAsJsonAsync(new
        {
            error = apiException.Message
        }, cancellationToken);

        return true;
    }
}
