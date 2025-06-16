using System.Text;

namespace Marketplace.Presentation.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Log request details
        _logger.LogInformation("=== REQUEST START ===");
        _logger.LogInformation($"Method: {context.Request.Method}");
        _logger.LogInformation($"Path: {context.Request.Path}");
        _logger.LogInformation($"Query: {context.Request.QueryString}");
        _logger.LogInformation($"Content-Type: {context.Request.ContentType}");
        _logger.LogInformation($"Content-Length: {context.Request.ContentLength}");
        
        // Log headers
        foreach (var header in context.Request.Headers)
        {
            _logger.LogInformation($"Header: {header.Key} = {header.Value}");
        }

        // Log form data for multipart requests
        if (context.Request.HasFormContentType)
        {
            try
            {
                _logger.LogInformation("=== FORM DATA ===");
                var form = await context.Request.ReadFormAsync();
                
                foreach (var field in form)
                {
                    _logger.LogInformation($"Form Field: {field.Key} = {field.Value}");
                }
                
                foreach (var file in form.Files)
                {
                    _logger.LogInformation($"File: {file.Name} = {file.FileName} ({file.Length} bytes, {file.ContentType})");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error reading form: {ex.Message}");
            }
        }

        _logger.LogInformation("=== REQUEST END ===");

        // Continue to next middleware
        await _next(context);
    }
}
