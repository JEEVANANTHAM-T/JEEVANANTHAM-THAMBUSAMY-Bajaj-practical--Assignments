
using System.Text.Json;

namespace eCommerce.Mvc.UI.CustomMiddlewares;

public class ProductLocationTrackingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ProductLocationTrackingMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    // Prevent multiple requests from writing to the file simultaneously.
    private static readonly SemaphoreSlim FileLock = new(1, 1);

    public ProductLocationTrackingMiddleware(
        RequestDelegate next,
        ILogger<ProductLocationTrackingMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Handle only POST /location/track requests.
        if (!context.Request.Path.Equals(
                "/location/track",
                StringComparison.OrdinalIgnoreCase) ||
            !HttpMethods.IsPost(context.Request.Method))
        {
            await _next(context);
            return;
        }

        try
        {
            // Read the JSON request body sent by Details.cshtml.
            var report = await context.Request.ReadFromJsonAsync<ProductLocationReport>(
                cancellationToken: context.RequestAborted);

            // Validate the received location report.
            if (report == null ||
                report.ProductId <= 0 ||
                string.IsNullOrWhiteSpace(report.ProductUrl) ||
                !report.ProductUrl.Equals(
                    $"/Products/Home/Details/{report.ProductId}",
                    StringComparison.OrdinalIgnoreCase) ||
                !double.IsFinite(report.Latitude) ||
                !double.IsFinite(report.Longitude) ||
                report.Latitude < -90 ||
                report.Latitude > 90 ||
                report.Longitude < -180 ||
                report.Longitude > 180 ||
                (report.Altitude.HasValue &&
                 !double.IsFinite(report.Altitude.Value)))
            {
                context.Response.StatusCode =
                    StatusCodes.Status400BadRequest;

                await context.Response.WriteAsync(
                    "Invalid location report.",
                    context.RequestAborted);

                return;
            }

            // Create App_Data folder inside the MVC project.
            var folder = Path.Combine(
                _environment.ContentRootPath,
                "App_Data");

            Directory.CreateDirectory(folder);

            // JSON Lines file path.
            var filePath = Path.Combine(
                folder,
                "product-location-logs.jsonl");

            // Prepare the record to save.
            var logEntry = new
            {
                report.ProductId,
                report.Latitude,
                report.Longitude,
                report.Altitude,
                report.ProductUrl,
                RecordedAtUtc = DateTime.UtcNow,
                RequestId = context.TraceIdentifier
            };

            var json = JsonSerializer.Serialize(logEntry);

            // Safely append the record to the file.
            await FileLock.WaitAsync(context.RequestAborted);

            try
            {
                await File.AppendAllTextAsync(
                    filePath,
                    json + Environment.NewLine,
                    context.RequestAborted);
            }
            finally
            {
                FileLock.Release();
            }

            _logger.LogInformation(
                "Product location recorded. ProductId: {ProductId}, RequestId: {RequestId}",
                report.ProductId,
                context.TraceIdentifier);

            context.Response.StatusCode =
                StatusCodes.Status200OK;

            await context.Response.WriteAsync(
                "Location recorded successfully.",
                context.RequestAborted);
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(
                ex,
                "Invalid JSON received by product location middleware.");

            context.Response.StatusCode =
                StatusCodes.Status400BadRequest;

            await context.Response.WriteAsync(
                "Invalid JSON location report.",
                context.RequestAborted);
        }
        catch (OperationCanceledException)
        {
            // The client disconnected or cancelled the request.
            _logger.LogInformation(
                "Product location request was cancelled.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to record product location.");

            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsync(
                "Unable to record location.",
                context.RequestAborted);
        }
    }
}

// Model representing the JSON sent by the browser.
public class ProductLocationReport
{
    public int ProductId { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public double? Altitude { get; set; }

    public string ProductUrl { get; set; } = string.Empty;
}
