using Marketplace.Domain.Entities;

namespace Marketplace.Application.Commands.CompanySchedule;

public record UpdateCompanyScheduleCommand(
    Guid Id,
    Guid? CompanyId,
    TimeSpan? OpenTime,
    TimeSpan? CloseTime,
    bool? IsClosed,
    Day? Day
);
