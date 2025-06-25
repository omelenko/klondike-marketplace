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

        // Log JSON request body
        if (context.Request.ContentType?.Contains("application/json") == true && context.Request.ContentLength > 0)
        {
            try
            {
                context.Request.EnableBuffering();
                context.Request.Body.Position = 0;

                using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
                var requestBody = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;

                _logger.LogInformation("Request Body: {RequestBody}", requestBody);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error reading request body: {Exception}", ex.Message);
            }
        }

        _logger.LogInformation("=== REQUEST END ===");

        // Capture response
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            // Continue to next middleware
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError("Exception in middleware pipeline: {Exception}", ex);
            throw;
        }
        finally
        {
            // Log response details
            _logger.LogInformation("=== RESPONSE START ===");
            _logger.LogInformation("Status Code: {StatusCode}", context.Response.StatusCode);

            // Log error details for 4xx and 5xx responses
            if (context.Response.StatusCode >= 400)
            {
                _logger.LogWarning("Error Response - Status: {StatusCode}, Path: {Path}",
                    context.Response.StatusCode, context.Request.Path);

                // Read response body for error details
                responseBody.Seek(0, SeekOrigin.Begin);
                var responseBodyText = await new StreamReader(responseBody).ReadToEndAsync();
                if (!string.IsNullOrEmpty(responseBodyText))
                {
                    _logger.LogWarning("Error Response Body: {ResponseBody}", responseBodyText);
                }
            }

            _logger.LogInformation("=== RESPONSE END ===");

            // Copy response back to original stream
            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);
        }
    }
}
