using Marketplace.Domain.Entities;

namespace Marketplace.Application.Requests;


public record StoreCompanyScheduleRequest(
    Guid CompanyId,
    TimeSpan OpenTime,
    TimeSpan CloseTime,
    bool IsClosed,
    Day Day
);

public record UpdateCompanyScheduleRequest(
    //Guid Id,
    Guid? CompanyId,
    TimeSpan? OpenTime,
    TimeSpan? CloseTime,
    bool? IsClosed,
    Day? Day
);
