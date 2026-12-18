using Integral.IdentityService.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Integral.IdentityService.API.Middlewares
{
    public class GlobalExceptionHandlingMiddleware
    {
        // Represents the next component in the HTTP request pipeline.
        private readonly RequestDelegate _next;

        // Used to record errors and warnings for debugging and monitoring.
        private readonly ILogger<GlobalExceptionHandlingMiddleware>
            _logger;

        public GlobalExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // Automatically called when an HTTP request reaches this middleware.
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Passes the request to the next middleware or controller.
                await _next(context);
            }
            catch (OperationCanceledException)
                when (context.RequestAborted.IsCancellationRequested)
            {
                // Client cancelled the request.
                // Prevents treating request cancellation as a server error.
                throw;
            }
            catch (Exception ex)
            {
                // If the response has already started, we cannot safely
                // replace its headers or status code.
                if (context.Response.HasStarted)
                {
                    throw;
                }

                // Maps application exceptions to appropriate HTTP status codes.
                var statusCode = ex switch
                {
                    InvalidCredentialsException =>
                        StatusCodes.Status401Unauthorized,

                    InvalidRefreshTokenException =>
                        StatusCodes.Status401Unauthorized,

                    // NEW: Handles insufficient permissions.
                    ForbiddenException =>
                        StatusCodes.Status403Forbidden,

                    ConflictException =>
                        StatusCodes.Status409Conflict,

                    NotFoundException =>
                        StatusCodes.Status404NotFound,

                    _ => StatusCodes.Status500InternalServerError
                };

                // Unexpected server errors are logged as errors,
                // while expected application failures are logged as warnings.
                if (statusCode == 500)
                {
                    _logger.LogError(
                        ex,
                        "Unhandled exception. TraceId: {TraceId}",
                        context.TraceIdentifier);
                }
                else
                {
                    _logger.LogWarning(
                        "Request failed with status {StatusCode}. TraceId: {TraceId}",
                        statusCode,
                        context.TraceIdentifier);
                }

                // ProblemDetails provides a standardized structure
                // for returning API error responses.
                var problemDetails = new ProblemDetails
                {
                    Status = statusCode,
                    Title = statusCode switch
                    {
                        401 => "Unauthorized",

                        // NEW: Error title for forbidden requests.
                        403 => "Forbidden",

                        409 => "Conflict",
                        404 => "Resource not found",
                        _ => "Internal server error"
                    },

                    // Hides internal server error details from the client
                    // to prevent exposing sensitive implementation information.
                    Detail = statusCode switch
                    {
                        500 => "An unexpected error occurred.",
                        401 => ex.Message,
                        _ => ex.Message
                    },

                    // Identifies the endpoint where the error occurred.
                    Instance = context.Request.Path.Value
                };

                // Helps developers identify the failed request
                // and find its corresponding logs.
                problemDetails.Extensions["traceId"] =
                    context.TraceIdentifier;

                // Clears the existing response before returning
                // the standardized error response.
                context.Response.Clear();
                context.Response.StatusCode = statusCode;

                if (statusCode == StatusCodes.Status401Unauthorized)
                {
                    context.Response.Headers["WWW-Authenticate"] = "Bearer";
                }

                // Returns the error as standardized JSON.
                // RequestAborted allows writing to stop if the client disconnects.
                await context.Response.WriteAsJsonAsync(
                    problemDetails,
                    options: null,
                    contentType: "application/problem+json",
                    cancellationToken: context.RequestAborted);
            }
        }
    }
}