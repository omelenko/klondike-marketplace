using Marketplace.Domain.Entities;

namespace Marketplace.Application.Commands.CompanySchedule;

public record StoreCompanyScheduleCommand(
    Guid CompanyId,
    TimeSpan OpenTime,
    TimeSpan CloseTime,
    bool IsClosed,
    Day Day
);
