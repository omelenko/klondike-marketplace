using Marketplace.Domain.Entities;

namespace Marketplace.Application.Responses;

public class CompanyScheduleResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public TimeSpan OpenTime { get; set; }
    public TimeSpan CloseTime { get; set; }
    public bool IsClosed { get; set; }
    public Day Day { get; set; }

    public CompanyScheduleResponse() { }
    public CompanyScheduleResponse(Guid id, Guid companyId, TimeSpan openTime, TimeSpan closeTime, bool isClosed, Day day)
    {
        Id = id;
        CompanyId = companyId;
        OpenTime = openTime;
        CloseTime = closeTime;
        IsClosed = isClosed;
        Day = day;
    }
}