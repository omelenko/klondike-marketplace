using System.Text;
using System.Text.Json;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;

namespace Marketplace.Presentation.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    private readonly IServiceProvider _serviceProvider;

    // Ендпоінти, які не потрібно логувати (щоб уникнути рекурсії та спаму)
    private readonly HashSet<string> _excludedPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/api/admin/logs",
        "/health",
        "/swagger",
        "/favicon.ico",
        "/_framework",
        "/css",
        "/js",
        "/images"
    };

    // HTTP методи, які потрібно логувати
    private readonly HashSet<string> _loggedMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "POST", "PUT", "DELETE", "PATCH"
    };

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger, IServiceProvider serviceProvider)
    {
        _next = next;
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Перевіряємо, чи потрібно логувати цей запит
        if (!ShouldLogRequest(context))
        {
            await _next(context);
            return;
        }

        var startTime = DateTime.UtcNow;
        var requestBody = await ReadRequestBodyAsync(context);

        // Створюємо копію response stream для читання
        var originalResponseBodyStream = context.Response.Body;
        using var responseBodyStream = new MemoryStream();
        context.Response.Body = responseBodyStream;

        Exception? exception = null;
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            exception = ex;
            throw;
        }
        finally
        {
            var endTime = DateTime.UtcNow;
            var duration = endTime - startTime;

            // Читаємо response body
            responseBodyStream.Seek(0, SeekOrigin.Begin);
            var responseBody = await new StreamReader(responseBodyStream).ReadToEndAsync();
            responseBodyStream.Seek(0, SeekOrigin.Begin);

            // Копіюємо response назад в оригінальний stream
            await responseBodyStream.CopyToAsync(originalResponseBodyStream);
            context.Response.Body = originalResponseBodyStream;

            // Логуємо запит
            await LogRequestAsync(context, requestBody, responseBody, duration, exception, startTime);
        }
    }

    private bool ShouldLogRequest(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";
        var method = context.Request.Method;

        // Виключаємо певні шляхи
        if (_excludedPaths.Any(excluded => path.StartsWith(excluded, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        // Логуємо важливі GET запити (адмін панель, перегляд даних)
        if (method == "GET")
        {
            var importantGetPaths = new[]
            {
                "/api/admin/users",
                "/api/admin/products",
                "/api/admin/orders",
                "/api/admin/companies",
                "/api/admin/categories",
                "/api/admin/security",
                "/api/admin/reports"
            };

            if (importantGetPaths.Any(importantPath => path.StartsWith(importantPath, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }
        }

        // Логуємо тільки певні HTTP методи або помилки
        return _loggedMethods.Contains(method) || context.Response.StatusCode >= 400;
    }

    private async Task<string> ReadRequestBodyAsync(HttpContext context)
    {
        try
        {
            context.Request.EnableBuffering();
            var buffer = new byte[Convert.ToInt32(context.Request.ContentLength ?? 0)];
            await context.Request.Body.ReadAsync(buffer, 0, buffer.Length);
            var requestBody = Encoding.UTF8.GetString(buffer);
            context.Request.Body.Position = 0;
            return requestBody;
        }
        catch
        {
            return "";
        }
    }

    private async Task LogRequestAsync(
        HttpContext context,
        string requestBody,
        string responseBody,
        TimeSpan duration,
        Exception? exception,
        DateTime startTime)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var logRepository = scope.ServiceProvider.GetRequiredService<ILogRepository>();

            var request = context.Request;
            var response = context.Response;

            // Визначаємо рівень логування
            var logLevel = DetermineLogLevel(response.StatusCode, exception);

            // Визначаємо категорію на основі шляху
            var category = DetermineCategoryFromPath(request.Path);

            // Визначаємо тип дії
            var actionType = DetermineActionType(request.Method, request.Path);

            // Отримуємо інформацію про користувача
            var userInfo = GetUserInfoFromContext(context);
            var userInfoObj = userInfo as dynamic;
            Guid? userId = userInfoObj?.userId;

            // Створюємо повідомлення з інформацією про користувача
            var message = CreateLogMessage(request, response, duration, exception, userInfo);

            // Визначаємо entity ID з URL (якщо є)
            var entityId = ExtractEntityIdFromPath(request.Path);

            // Визначаємо тип entity
            var entityType = DetermineEntityTypeFromPath(request.Path);

            // Створюємо додаткові дані з інформацією про користувача
            var additionalData = CreateAdditionalData(request, response, requestBody, responseBody, duration, exception, userInfo);

            // Створюємо лог
            var log = new Log(
                logLevel,
                category,
                message,
                userId,
                entityId,
                entityType,
                JsonSerializer.Serialize(additionalData),
                GetClientIpAddress(context),
                request.Headers["User-Agent"].ToString()
            );

            await logRepository.AddAsync(log, CancellationToken.None);
        }
        catch (Exception ex)
        {
            // Не кидаємо помилку, щоб не зламати основний запит
            _logger.LogError(ex, "Failed to log request");
        }
    }

    private Domain.Entities.LogLevel DetermineLogLevel(int statusCode, Exception? exception)
    {
        if (exception != null) return Domain.Entities.LogLevel.Error;
        if (statusCode >= 500) return Domain.Entities.LogLevel.Error;
        if (statusCode >= 400) return Domain.Entities.LogLevel.Warning;
        return Domain.Entities.LogLevel.Info;
    }

    private string DetermineCategoryFromPath(PathString path)
    {
        var pathValue = path.Value?.ToLower() ?? "";

        if (pathValue.Contains("/admin/users")) return "USER_MANAGEMENT";
        if (pathValue.Contains("/admin/products")) return "PRODUCT_MANAGEMENT";
        if (pathValue.Contains("/admin/orders")) return "ORDER_MANAGEMENT";
        if (pathValue.Contains("/admin/categories")) return "CATEGORY_MANAGEMENT";
        if (pathValue.Contains("/admin/companies")) return "SELLER_MANAGEMENT";
        if (pathValue.Contains("/admin/security")) return "SECURITY";
        if (pathValue.Contains("/admin")) return "ADMIN_DASHBOARD";

        if (pathValue.Contains("/auth")) return "AUTHENTICATION";
        if (pathValue.Contains("/products")) return "PRODUCT_CATALOG";
        if (pathValue.Contains("/cart")) return "SHOPPING_CART";
        if (pathValue.Contains("/orders")) return "CHECKOUT";
        if (pathValue.Contains("/users/profile")) return "USER_PROFILE";
        if (pathValue.Contains("/wishlist")) return "WISHLIST";
        if (pathValue.Contains("/reviews")) return "REVIEWS";

        return "SYSTEM";
    }

    private string DetermineActionType(string method, PathString path)
    {
        return method.ToUpper() switch
        {
            "POST" => "CREATE",
            "PUT" => "UPDATE",
            "PATCH" => "UPDATE",
            "DELETE" => "DELETE",
            "GET" => "READ",
            _ => "UNKNOWN"
        };
    }

    private string CreateLogMessage(HttpRequest request, HttpResponse response, TimeSpan duration, Exception? exception, object userInfo)
    {
        var method = request.Method;
        var path = request.Path;
        var statusCode = response.StatusCode;
        var durationMs = (int)duration.TotalMilliseconds;

        // Отримуємо інформацію про користувача
        var userInfoObj = userInfo as dynamic;
        var userDescription = userInfoObj?.isAuthenticated == true
            ? $"{userInfoObj.username} ({userInfoObj.role})"
            : "Anonymous";

        if (exception != null)
        {
            return $"[{userDescription}] {method} {path} failed with exception: {exception.Message} (Duration: {durationMs}ms)";
        }

        return $"[{userDescription}] {method} {path} completed with status {statusCode} (Duration: {durationMs}ms)";
    }

    private Guid? GetUserIdFromContext(HttpContext context)
    {
        // Спробуємо отримати ID користувача з різних джерел
        var userIdClaim = context.User?.FindFirst("sub") ??
                         context.User?.FindFirst("id") ??
                         context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

        if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return userId;
        }
        return null;
    }

    private object GetUserInfoFromContext(HttpContext context)
    {
        if (context.User?.Identity?.IsAuthenticated != true)
        {
            return new
            {
                isAuthenticated = false,
                userId = (Guid?)null,
                username = "Anonymous",
                email = (string?)null,
                role = "Anonymous",
                ipAddress = GetClientIpAddress(context)
            };
        }

        var userId = GetUserIdFromContext(context);
        var email = context.User?.FindFirst("email")?.Value ??
                   context.User?.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        var username = context.User?.FindFirst("username")?.Value ??
                      context.User?.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value ??
                      email?.Split('@')[0] ?? "Unknown";
        var role = context.User?.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "Unknown";

        return new
        {
            isAuthenticated = true,
            userId = userId,
            username = username,
            email = email,
            role = role,
            ipAddress = GetClientIpAddress(context)
        };
    }

    private Guid? ExtractEntityIdFromPath(PathString path)
    {
        var pathValue = path.Value ?? "";
        var segments = pathValue.Split('/', StringSplitOptions.RemoveEmptyEntries);

        // Шукаємо GUID в останньому сегменті URL
        if (segments.Length > 0 && Guid.TryParse(segments.Last(), out var entityId))
        {
            return entityId;
        }

        return null;
    }

    private string? DetermineEntityTypeFromPath(PathString path)
    {
        var pathValue = path.Value?.ToLower() ?? "";

        if (pathValue.Contains("/users")) return "User";
        if (pathValue.Contains("/products")) return "Product";
        if (pathValue.Contains("/orders")) return "Order";
        if (pathValue.Contains("/categories")) return "Category";
        if (pathValue.Contains("/companies")) return "Company";
        if (pathValue.Contains("/reviews")) return "Review";

        return null;
    }

    private object CreateAdditionalData(
        HttpRequest request,
        HttpResponse response,
        string requestBody,
        string responseBody,
        TimeSpan duration,
        Exception? exception,
        object userInfo)
    {
        var data = new
        {
            user = userInfo, // Додаємо повну інформацію про користувача
            request = new
            {
                method = request.Method,
                path = request.Path.Value,
                query = request.QueryString.Value,
                headers = request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString()),
                contentType = request.ContentType,
                contentLength = request.ContentLength,
                body = TruncateString(requestBody, 1000) // Обмежуємо розмір
            },
            response = new
            {
                statusCode = response.StatusCode,
                contentType = response.ContentType,
                contentLength = response.ContentLength,
                body = TruncateString(responseBody, 1000) // Обмежуємо розмір
            },
            performance = new
            {
                durationMs = (int)duration.TotalMilliseconds,
                timestamp = DateTime.UtcNow
            },
            error = exception != null ? new
            {
                message = exception.Message,
                type = exception.GetType().Name,
                stackTrace = TruncateString(exception.StackTrace ?? "", 2000)
            } : null
        };

        return data;
    }

    private string GetClientIpAddress(HttpContext context)
    {
        var ipAddress = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = context.Request.Headers["X-Real-IP"].FirstOrDefault();
        }
        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = context.Connection.RemoteIpAddress?.ToString();
        }
        return ipAddress ?? "Unknown";
    }

    private string TruncateString(string input, int maxLength)
    {
        if (string.IsNullOrEmpty(input) || input.Length <= maxLength)
            return input;

        return input.Substring(0, maxLength) + "...";
    }
}
