using Marketplace.Domain.Entities;

namespace Marketplace.Application.Responses;

public record CompanyScheduleResponse(
    Guid Id,
    Guid CompanyId,
    TimeSpan OpenTime,
    TimeSpan CloseTime,
    bool IsClosed,
    Day Day
);
