using Marketplace.Application.Queries.Security;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Admin;

[ApiController]
[Route("api/admin/security")]
[Authorize(Roles = "Admin")] // Тільки адміністратори
public class AdminSecurityController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminSecurityController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpGet("logs")]
    public async Task<IActionResult> GetLogs(
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = true,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        [FromQuery] string? level = null,
        [FromQuery] string? category = null,
        [FromQuery] Guid? userId = null,
        [FromQuery] string? userEmail = null,
        [FromQuery] Guid? entityId = null,
        [FromQuery] string? entityType = null,
        [FromQuery] string? ipAddress = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetLogsQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize,
            level,
            category,
            userId,
            userEmail,
            entityId,
            entityType,
            ipAddress,
            fromDate,
            toDate);

        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(response));
    }

    [HttpGet("audit-trail")]
    public async Task<IActionResult> GetAuditTrail(
        [FromQuery] string? action = null,
        [FromQuery] Guid? userId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        // TODO: Implement getting audit trail from database
        var auditEntries = new[]
        {
            new
            {
                id = 1,
                timestamp = DateTime.UtcNow.AddMinutes(-5),
                action = "USER_CREATED",
                userId = Guid.NewGuid(),
                userName = "admin@example.com",
                targetId = Guid.NewGuid(),
                targetType = "User",
                details = "Created new user account",
                ipAddress = "192.168.1.100"
            },
            new
            {
                id = 2,
                timestamp = DateTime.UtcNow.AddMinutes(-10),
                action = "SELLER_REQUEST_APPROVED",
                userId = Guid.NewGuid(),
                userName = "moderator@example.com",
                targetId = Guid.NewGuid(),
                targetType = "SellerRequest",
                details = "Approved seller request",
                ipAddress = "192.168.1.102"
            }
        };

        var response = new
        {
            auditEntries,
            pagination = new
            {
                total = auditEntries.Length,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)auditEntries.Length / pageSize)
            }
        };

        return Ok(ApiResponse<object>.SuccessWithData(response));
    }

    [HttpGet("security-settings")]
    public async Task<IActionResult> GetSecuritySettings(CancellationToken cancellationToken)
    {
        // TODO: Implement getting security settings from database
        var settings = new
        {
            passwordPolicy = new
            {
                minLength = 8,
                requireUppercase = true,
                requireLowercase = true,
                requireNumbers = true,
                requireSpecialChars = true,
                maxAge = 90 // days
            },
            sessionSettings = new
            {
                sessionTimeout = 30, // minutes
                maxConcurrentSessions = 3,
                requireReauthentication = false
            },
            twoFactorAuth = new
            {
                enabled = false,
                required = false,
                methods = new[] { "SMS", "Email", "Authenticator" }
            },
            ipWhitelist = new
            {
                enabled = false,
                addresses = new[] { "192.168.1.0/24", "10.0.0.0/8" }
            },
            rateLimiting = new
            {
                enabled = true,
                requestsPerMinute = 60,
                burstLimit = 100
            }
        };

        return Ok(ApiResponse<object>.SuccessWithData(settings));
    }

    [HttpPut("security-settings")]
    public async Task<IActionResult> UpdateSecuritySettings([FromBody] object settings, CancellationToken cancellationToken)
    {
        // TODO: Implement updating security settings in database
        return Ok(ApiResponse.SuccessResponse("Security settings updated successfully"));
    }

    [HttpGet("active-sessions")]
    public async Task<IActionResult> GetActiveSessions(CancellationToken cancellationToken)
    {
        // TODO: Implement getting active sessions from database or cache
        var sessions = new[]
        {
            new
            {
                id = Guid.NewGuid(),
                userId = Guid.NewGuid(),
                userName = "admin@example.com",
                ipAddress = "192.168.1.100",
                userAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36",
                loginTime = DateTime.UtcNow.AddHours(-2),
                lastActivity = DateTime.UtcNow.AddMinutes(-5),
                isCurrentSession = true
            },
            new
            {
                id = Guid.NewGuid(),
                userId = Guid.NewGuid(),
                userName = "moderator@example.com",
                ipAddress = "192.168.1.102",
                userAgent = "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36",
                loginTime = DateTime.UtcNow.AddHours(-1),
                lastActivity = DateTime.UtcNow.AddMinutes(-10),
                isCurrentSession = false
            }
        };

        return Ok(ApiResponse<object>.SuccessWithData(sessions));
    }

    [HttpDelete("active-sessions/{sessionId}")]
    public async Task<IActionResult> TerminateSession([FromRoute] Guid sessionId, CancellationToken cancellationToken)
    {
        // TODO: Implement session termination
        return Ok(ApiResponse.SuccessResponse("Session terminated successfully"));
    }

    [HttpPost("force-logout-user/{userId}")]
    public async Task<IActionResult> ForceLogoutUser([FromRoute] Guid userId, CancellationToken cancellationToken)
    {
        // TODO: Implement force logout for specific user
        return Ok(ApiResponse.SuccessResponse("User logged out from all sessions"));
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetSecurityStatistics(
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var from = fromDate ?? DateTime.UtcNow.AddDays(-7);
        var to = toDate ?? DateTime.UtcNow;

        var query = new GetLogsQuery(
            FromDate: from,
            ToDate: to,
            PageSize: int.MaxValue);

        var response = await _mediator.Send(query, cancellationToken);

        if (!response.Data.Any())
        {
            return Ok(ApiResponse<object>.SuccessWithData(new
            {
                totalLogs = 0,
                errorCount = 0,
                warningCount = 0,
                infoCount = 0,
                uniqueUsers = 0,
                uniqueIpAddresses = 0,
                topCategories = new List<object>(),
                recentErrors = new List<object>(),
                logsByLevel = new Dictionary<string, int>(),
                logsByCategory = new Dictionary<string, int>(),
                logsByDay = new Dictionary<string, int>(),
                logsByHour = new Dictionary<string, int>(),
                dateRange = new { from = from, to = to },
                lastUpdated = DateTime.UtcNow
            }));
        }

        var logs = response.Data;
        var totalLogs = logs.Count();
        var errorCount = logs.Count(l => l.Level == "Error" || l.Level == "Critical");
        var warningCount = logs.Count(l => l.Level == "Warning");
        var infoCount = logs.Count(l => l.Level == "Info");
        var uniqueUsers = logs.Where(l => l.UserId.HasValue).Select(l => l.UserId).Distinct().Count();
        var uniqueIpAddresses = logs.Where(l => !string.IsNullOrEmpty(l.IpAddress)).Select(l => l.IpAddress).Distinct().Count();

        // Статистика за рівнями логів
        var logsByLevel = logs
            .GroupBy(l => l.Level)
            .ToDictionary(g => g.Key, g => g.Count());

        // Статистика за категоріями
        var logsByCategory = logs
            .GroupBy(l => l.Category)
            .ToDictionary(g => g.Key, g => g.Count());

        // Статистика за днями
        var logsByDay = logs
            .GroupBy(l => l.Timestamp.Date)
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key.ToString("yyyy-MM-dd"), g => g.Count());

        // Статистика за годинами (останні 24 години)
        var last24Hours = DateTime.UtcNow.AddHours(-24);
        var logsByHour = logs
            .Where(l => l.Timestamp >= last24Hours)
            .GroupBy(l => l.Timestamp.Hour)
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key.ToString("00") + ":00", g => g.Count());

        var topCategories = logs
            .GroupBy(l => l.Category)
            .Select(g => new { category = g.Key, count = g.Count() })
            .OrderByDescending(x => x.count)
            .Take(10)
            .ToList();

        var recentErrors = logs
            .Where(l => l.Level == "Error" || l.Level == "Critical")
            .OrderByDescending(l => l.Timestamp)
            .Take(5)
            .Select(l => new { l.Message, l.Category, l.Timestamp, l.IpAddress })
            .ToList();

        return Ok(ApiResponse<object>.SuccessWithData(new
        {
            totalLogs,
            errorCount,
            warningCount,
            infoCount,
            uniqueUsers,
            uniqueIpAddresses,
            topCategories,
            recentErrors,
            logsByLevel,
            logsByCategory,
            logsByDay,
            logsByHour,
            dateRange = new { from = from, to = to },
            lastUpdated = DateTime.UtcNow
        }));
    }

    [HttpGet("export-logs")]
    public async Task<IActionResult> ExportLogs(
        [FromQuery] string? level = null,
        [FromQuery] string? category = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] string format = "csv",
        CancellationToken cancellationToken = default)
    {
        var query = new GetLogsQuery(
            Level: level,
            Category: category,
            FromDate: fromDate,
            ToDate: toDate,
            PageSize: int.MaxValue);

        var response = await _mediator.Send(query, cancellationToken);

        if (format.ToLower() == "csv")
        {
            var csv = "Timestamp,Level,Category,Message,User,IP Address\n";
            foreach (var log in response.Data)
            {
                csv += $"{log.Timestamp:yyyy-MM-dd HH:mm:ss},{log.Level},{log.Category},\"{log.Message}\",{log.UserName ?? "N/A"},{log.IpAddress ?? "N/A"}\n";
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
            return File(bytes, "text/csv", $"security-logs-{DateTime.Now:yyyyMMdd-HHmmss}.csv");
        }

        return BadRequest(ApiResponse<object>.Failure("Unsupported export format. Only 'csv' is supported."));
    }

    [HttpGet("suspicious-activities")]
    public async Task<IActionResult> GetSuspiciousActivities(
        [FromQuery] string? activityType = null,
        [FromQuery] string? severity = null,
        [FromQuery] string? status = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        // TODO: Implement getting suspicious activities from database
        var activities = new object[]
        {
            new
            {
                id = Guid.NewGuid(),
                activityType = "MULTIPLE_FAILED_LOGINS",
                description = "Multiple failed login attempts from same IP",
                ipAddress = "192.168.1.101",
                userId = (Guid?)null,
                userName = (string?)null,
                userEmail = (string?)null,
                timestamp = DateTime.UtcNow.AddMinutes(-30),
                severity = "HIGH",
                status = "ACTIVE",
                additionalData = new { attempts = 5, timeWindow = "5 minutes" }
            },
            new
            {
                id = Guid.NewGuid(),
                activityType = "UNUSUAL_LOGIN_LOCATION",
                description = "Login from unusual geographic location",
                ipAddress = "203.0.113.1",
                userId = Guid.NewGuid(),
                userName = "user@example.com",
                userEmail = "user@example.com",
                timestamp = DateTime.UtcNow.AddHours(-2),
                severity = "MEDIUM",
                status = "REVIEWED",
                additionalData = new { previousLocation = "Ukraine", currentLocation = "Unknown" }
            }
        };

        var response = new
        {
            activities,
            pagination = new
            {
                total = activities.Length,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)activities.Length / pageSize)
            }
        };

        return Ok(ApiResponse<object>.SuccessWithData(response));
    }

    [HttpGet("blocked-ips")]
    public async Task<IActionResult> GetBlockedIps(
        [FromQuery] bool? isActive = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        // TODO: Implement getting blocked IPs from database
        var blockedIps = new object[]
        {
            new
            {
                id = Guid.NewGuid(),
                ipAddress = "192.168.1.101",
                reason = "Multiple failed login attempts",
                blockedAt = DateTime.UtcNow.AddHours(-6),
                expiresAt = DateTime.UtcNow.AddHours(18),
                blockedByUserId = Guid.NewGuid(),
                blockedByUserName = "admin@example.com",
                isActive = true,
                attemptsCount = 15,
                notes = "Automated block due to suspicious activity"
            },
            new
            {
                id = Guid.NewGuid(),
                ipAddress = "203.0.113.1",
                reason = "Manual block - suspicious behavior",
                blockedAt = DateTime.UtcNow.AddDays(-1),
                expiresAt = (DateTime?)null,
                blockedByUserId = Guid.NewGuid(),
                blockedByUserName = "moderator@example.com",
                isActive = true,
                attemptsCount = 0,
                notes = "Permanent block for security reasons"
            }
        };

        var response = new
        {
            blockedIps,
            pagination = new
            {
                total = blockedIps.Length,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)blockedIps.Length / pageSize)
            }
        };

        return Ok(ApiResponse<object>.SuccessWithData(response));
    }

    [HttpPost("block-ip")]
    public async Task<IActionResult> BlockIp([FromBody] BlockIpRequest request, CancellationToken cancellationToken)
    {
        // TODO: Implement IP blocking
        return Ok(ApiResponse.SuccessResponse($"IP address {request.IpAddress} has been blocked successfully."));
    }

    [HttpDelete("blocked-ips/{id}")]
    public async Task<IActionResult> UnblockIp([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        // TODO: Implement IP unblocking
        return Ok(ApiResponse.SuccessResponse("IP address has been unblocked successfully."));
    }

    [HttpPut("suspicious-activities/{id}/status")]
    public async Task<IActionResult> UpdateSuspiciousActivityStatus(
        [FromRoute] Guid id,
        [FromBody] UpdateActivityStatusRequest request,
        CancellationToken cancellationToken)
    {
        // TODO: Implement status update
        return Ok(ApiResponse.SuccessResponse("Suspicious activity status updated successfully."));
    }
}

// Request DTOs
public class BlockIpRequest
{
    public string IpAddress { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public DateTime? ExpiresAt { get; set; }
    public string? Notes { get; set; }
}

public class UpdateActivityStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
