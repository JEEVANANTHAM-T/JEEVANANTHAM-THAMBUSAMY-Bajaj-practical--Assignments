
using System.Diagnostics;

namespace eCommerce.Mvc.UI.CustomMiddlewares
{
    public class RequestCorrelationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestCorrelationMiddleware> _logger;

        public RequestCorrelationMiddleware(
            RequestDelegate next,
            ILogger<RequestCorrelationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            // 1. Generate a unique ID for this request.
            string requestId = Guid.NewGuid().ToString();

            // 2. Assign the ID to the current HTTP context.
            context.TraceIdentifier = requestId;

            // 3. Add the request ID to the response headers.
            context.Response.OnStarting(() =>
            {
                context.Response.Headers["X-Request-ID"] = requestId;

                return Task.CompletedTask;
            });

            // 4. Start measuring request execution time.
            var stopwatch = Stopwatch.StartNew();

            // 5. Log request information.
            _logger.LogInformation(
                "REQUEST STARTED | RequestId: {RequestId} | Method: {Method} | Path: {Path}",
                requestId,
                context.Request.Method,
                context.Request.Path);

            try
            {
                // 6. Pass the request to the next middleware.
                await _next(context);
            }
            catch (Exception ex)
            {
                // 7. Log the exception if the request fails.
                _logger.LogError(
                    ex,
                    "REQUEST FAILED | RequestId: {RequestId}",
                    requestId);

                throw;
            }
            finally
            {
                // 8. Stop measuring execution time.
                stopwatch.Stop();

                // 9. Log response information.
                _logger.LogInformation(
                    "REQUEST COMPLETED | RequestId: {RequestId} | Status: {StatusCode} | Duration: {Duration} ms",
                    requestId,
                    context.Response.StatusCode,
                    stopwatch.ElapsedMilliseconds);
            }
        }
    }
}
