using Serilog.Context;

namespace Integral.IdentityService.API.Middlewares
{
    public class CorrelationIdMiddleware
    {
        // Custom HTTP header used to track a request across microservices.
        private const string HeaderName = "X-Correlation-ID";

        private readonly RequestDelegate _next;

        public CorrelationIdMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Retrieves the correlation ID from the incoming request header.
            var incomingId = context.Request.Headers[HeaderName].ToString();

            // Reuses the incoming ID if it is a valid GUID.
            // Otherwise, generates a new unique correlation ID.
            var correlationId = Guid.TryParse(incomingId, out var parsedId)
                ? parsedId.ToString()
                : Guid.NewGuid().ToString();

            // Stores the correlation ID so other components can access it
            // throughout the current HTTP request.
            context.Items["CorrelationId"] = correlationId;

            // OnStarting executes just before the response headers are sent.
            // Returns the correlation ID to the client through the response header.
            context.Response.OnStarting(() =>
            {
                context.Response.Headers[HeaderName] = correlationId;

                return Task.CompletedTask;
            });

            // Adds the correlation ID to Serilog's logging context.
            // With FromLogContext configured, downstream logs include this ID.
            using (LogContext.PushProperty("CorrelationId", correlationId))
            {
                await _next(context);
            }
        }
    }
}
