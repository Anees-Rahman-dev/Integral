using Microsoft.AspNetCore.Mvc;

namespace Integral.IdentityService.API.Middlewares
{
    public class GlobalExceptionHandlingMiddleware
    {
        // Represents the next component in the HTTP request pipeline.
        private readonly RequestDelegate _next;

        // Used to log exceptions and error details.
        private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

        public GlobalExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // ASP.NET Core calls InvokeAsync when a request reaches this middleware.
        // HttpContext contains the current HTTP request and response information.
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Passes the request to the next component in the pipeline.
                await _next(context);
            }

            // Handles cancellation when the client disconnects or cancels the request.
            // Request cancellation should not be treated as an internal server error.
            catch (OperationCanceledException)
                when (context.RequestAborted.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                // Logs exception details and stack trace.
                // TraceIdentifier helps identify the request that caused the error.
                _logger.LogError(
                    ex,
                    "Unhandled exception occurred. TraceId: {TraceId}",
                    context.TraceIdentifier);

                // If the response has already started, we cannot safely
                // replace its status code, headers or body.
                if (context.Response.HasStarted)
                {
                    throw;
                }

                // Clears the existing response before creating an error response.
                context.Response.Clear();

                // ProblemDetails provides a standardized HTTP error response.
                // A generic error message prevents exposing sensitive internal details.
                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Internal Server Error",
                    Detail = "An unexpected error occurred.",
                    Instance = context.Request.Path
                };

                // Adds the request's unique trace ID to the error response
                // so developers can match client errors with server logs.
                problemDetails.Extensions["traceId"] =
                    context.TraceIdentifier;

                problemDetails.Extensions["correlationId"] =
                    context.Items["CorrelationId"];

                context.Response.StatusCode =
                    StatusCodes.Status500InternalServerError;

                // Serializes ProblemDetails into JSON and sends it to the client.
                // RequestAborted allows writing to be cancelled if the client disconnects.
                await context.Response.WriteAsJsonAsync(
                    problemDetails,
                    options: null,
                    contentType: "application/problem+json",
                    cancellationToken: context.RequestAborted);
            }
        }
    }
}