using FluentValidation;
using Marketplace.Domain.Exceptions;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Security.Authentication;
using System.Text.Json;

namespace Marketplace.Presentation.Middleware;

public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (exception is SecurityTokenException || exception is AuthenticationException)
        {
            _logger.LogError(exception, "Authentication error: {Message}", exception.Message);
            // Log token details if available
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader))
            {
                _logger.LogInformation("Auth header present: {Length} chars", authHeader.Length);
            }
            else
            {
                _logger.LogWarning("No Authorization header present");
            }
        }

        _logger.LogError(exception, "An unhandled exception occurred");

        var statusCode = GetStatusCode(exception);
        var response = CreateProblemDetails(exception, statusCode);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(response, options);
        await context.Response.WriteAsync(json);
    }

    private static HttpStatusCode GetStatusCode(Exception exception)
    {
        return exception switch
        {
            ValidationException => HttpStatusCode.BadRequest,
            DomainException => HttpStatusCode.BadRequest,
            KeyNotFoundException => HttpStatusCode.NotFound,
            UnauthorizedAccessException => HttpStatusCode.Unauthorized,
            _ => HttpStatusCode.InternalServerError
        };
    }

    private object CreateProblemDetails(Exception exception, HttpStatusCode statusCode)
    {
        // For validation exceptions, include validation errors
        if (exception is ValidationException validationException)
        {
            var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

            return new
            {
                success = false,
                message = "Validation failed",
                errors,
                code = "validation_error"
            };
        }

        // For domain exceptions, use the message directly
        if (exception is DomainException)
        {
            return new
            {
                success = false,
                message = exception.Message,
                code = "domain_error"
            };
        }

        // For other exceptions, provide a generic message in production
        var isDevelopment = _environment.IsDevelopment();
        return new
        {
            success = false,
            message = isDevelopment ? exception.Message : GetDefaultMessageForStatusCode(statusCode),
            stackTrace = isDevelopment ? exception.StackTrace : null,
            code = statusCode.ToString().ToLower()
        };
    }

    private static string GetDefaultMessageForStatusCode(HttpStatusCode statusCode)
    {
        return statusCode switch
        {
            HttpStatusCode.NotFound => "Запитаний ресурс не знайдено.",
            HttpStatusCode.BadRequest => "Некоректний запит. Перевірте правильність введених даних.",
            HttpStatusCode.Unauthorized => "Необхідно авторизуватися для виконання цієї дії.",
            HttpStatusCode.Forbidden => "У вас немає прав для виконання цієї дії.",
            HttpStatusCode.InternalServerError => "Сталася внутрішня помилка сервера. Спробуйте пізніше.",
            _ => "Сталася помилка при обробці запиту."
        };
    }
}

// Extension method for registering the middleware
public static class GlobalExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GlobalExceptionHandlingMiddleware>();
    }
}
