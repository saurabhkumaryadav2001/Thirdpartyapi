using System.Net;
using System.Text.Json;

namespace ThirdPartyApiDemo.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "Third-party API request failed.");

            var statusCode = exception.StatusCode is { } externalStatus &&
                             (int)externalStatus >= 400 && (int)externalStatus < 500
                ? HttpStatusCode.BadGateway
                : HttpStatusCode.BadGateway;

            await WriteErrorAsync(context, statusCode,
                "The external service could not complete the request. Please try again later.");
        }
        catch (TaskCanceledException exception) when (!context.RequestAborted.IsCancellationRequested)
        {
            logger.LogError(exception, "Third-party API request timed out.");
            await WriteErrorAsync(context, HttpStatusCode.GatewayTimeout,
                "The external service took too long to respond. Please try again later.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An unexpected error occurred.");
            await WriteErrorAsync(context, HttpStatusCode.InternalServerError,
                "An unexpected server error occurred.");
        }
    }

    private static async Task WriteErrorAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string message)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var payload = JsonSerializer.Serialize(new
        {
            statusCode = (int)statusCode,
            message,
            traceId = context.TraceIdentifier
        });

        await context.Response.WriteAsync(payload);
    }
}
