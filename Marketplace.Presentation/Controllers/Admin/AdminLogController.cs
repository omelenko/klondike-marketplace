using Marketplace.Application.Queries.Log;
using Marketplace.Application.Commands.Log;
using Marketplace.Application.DTOs.Log;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DomainLogLevel = Marketplace.Domain.Entities.LogLevel;

namespace Marketplace.Presentation.Controllers.Admin;

[ApiController]
[Route("api/admin/logs")]
[Authorize(Roles = "Admin")]
public class AdminLogController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminLogController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetLogs(
        [FromQuery] string? level = null,
        [FromQuery] string? category = null,
        [FromQuery] Guid? userId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        DomainLogLevel? logLevel = null;
        if (!string.IsNullOrEmpty(level) && Enum.TryParse<DomainLogLevel>(level, true, out var parsedLevel))
        {
            logLevel = parsedLevel;
        }

        var query = new GetLogsQuery(logLevel, category, userId, from, to, page, pageSize);
        var result = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PagedResponse<LogResponse>>.SuccessWithData(result));
    }



    [HttpPost]
    [AllowAnonymous] // Дозволяємо анонімні запити для логування з frontend
    public async Task<IActionResult> CreateLog([FromBody] CreateLogRequest request, CancellationToken cancellationToken)
    {
        // Отримуємо IP адресу з запиту
        var ipAddress = request.IpAddress ?? GetClientIpAddress();
        var userAgent = request.UserAgent ?? Request.Headers["User-Agent"].ToString();

        var command = new CreateLogCommand(
            request.Level,
            request.Category,
            request.Message,
            request.ActionType,
            request.UserId,
            request.EntityId,
            request.EntityType,
            request.AdditionalData,
            ipAddress,
            userAgent
        );

        var logId = await _mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<Guid>.SuccessWithData(logId, "Log created successfully"));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetLogById(Guid id, CancellationToken cancellationToken)
    {
        // For now, we'll implement this as a simple query
        // In a real application, you might want to create a specific query for this
        var query = new GetLogsQuery(Page: 1, PageSize: 1);
        var result = await _mediator.Send(query, cancellationToken);

        var log = result.Data.FirstOrDefault(l => l.Id == id);
        if (log == null)
        {
            return NotFound(ApiResponse.Failure("Log not found"));
        }

        return Ok(ApiResponse<LogResponse>.SuccessWithData(log));
    }

    [HttpGet("categories")]
    [AllowAnonymous] // Дозволяємо анонімні запити для dropdown списків
    public IActionResult GetLogCategories()
    {
        var categories = new[]
        {
            LogCategories.User,
            LogCategories.Product,
            LogCategories.Order,
            LogCategories.Payment,
            LogCategories.Authentication,
            LogCategories.Authorization,
            LogCategories.System,
            LogCategories.Database,
            LogCategories.Api,
            LogCategories.Security
        };

        return Ok(ApiResponse<string[]>.SuccessWithData(categories));
    }

    [HttpGet("levels")]
    [AllowAnonymous] // Дозволяємо анонімні запити для dropdown списків
    public IActionResult GetLogLevels()
    {
        var levels = Enum.GetNames<DomainLogLevel>();
        return Ok(ApiResponse<string[]>.SuccessWithData(levels));
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetLogStats(
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        var fromDate = from ?? DateTime.UtcNow.AddDays(-7);
        var toDate = to ?? DateTime.UtcNow;

        // Отримуємо всі логи за період
        var allLogsQuery = new GetLogsQuery(From: fromDate, To: toDate, Page: 1, PageSize: int.MaxValue);
        var allLogs = await _mediator.Send(allLogsQuery, cancellationToken);

        // Статистика за рівнями логів
        var logsByLevel = allLogs.Data
            .GroupBy(l => l.Level)
            .ToDictionary(g => g.Key, g => g.Count());

        // Статистика за категоріями
        var logsByCategory = allLogs.Data
            .GroupBy(l => l.Category)
            .ToDictionary(g => g.Key, g => g.Count());

        // Статистика за днями
        var logsByDay = allLogs.Data
            .GroupBy(l => l.Timestamp.Date)
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key.ToString("yyyy-MM-dd"), g => g.Count());

        // Статистика за годинами (останні 24 години)
        var last24Hours = DateTime.UtcNow.AddHours(-24);
        var logsByHour = allLogs.Data
            .Where(l => l.Timestamp >= last24Hours)
            .GroupBy(l => l.Timestamp.Hour)
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key.ToString("00") + ":00", g => g.Count());

        // Топ користувачів за активністю
        var topUsers = allLogs.Data
            .Where(l => l.UserId.HasValue)
            .GroupBy(l => l.UserId)
            .OrderByDescending(g => g.Count())
            .Take(10)
            .ToDictionary(g => g.Key?.ToString() ?? "Unknown", g => g.Count());

        // Статистика помилок
        var errorStats = new
        {
            TotalErrors = allLogs.Data.Count(l => l.Level == "ERROR" || l.Level == "CRITICAL"),
            ErrorsByDay = allLogs.Data
                .Where(l => l.Level == "ERROR" || l.Level == "CRITICAL")
                .GroupBy(l => l.Timestamp.Date)
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key.ToString("yyyy-MM-dd"), g => g.Count()),
            CriticalErrors = allLogs.Data.Count(l => l.Level == "CRITICAL"),
            RecentErrors = allLogs.Data
                .Where(l => (l.Level == "ERROR" || l.Level == "CRITICAL") && l.Timestamp >= DateTime.UtcNow.AddHours(-1))
                .Count()
        };

        var stats = new
        {
            TotalLogs = allLogs.TotalCount,
            LogsByLevel = logsByLevel,
            LogsByCategory = logsByCategory,
            LogsByDay = logsByDay,
            LogsByHour = logsByHour,
            TopUsers = topUsers,
            ErrorStats = errorStats,
            DateRange = new { From = fromDate, To = toDate },
            LastUpdated = DateTime.UtcNow,
            Period = new
            {
                Days = (toDate - fromDate).Days,
                Hours = (DateTime.UtcNow - fromDate).TotalHours
            }
        };

        return Ok(ApiResponse<object>.SuccessWithData(stats));
    }

    private string GetClientIpAddress()
    {
        // Спробуємо отримати IP з різних заголовків
        var ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = HttpContext.Request.Headers["X-Real-IP"].FirstOrDefault();
        }
        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        }

        return ipAddress ?? "Unknown";
    }
}
