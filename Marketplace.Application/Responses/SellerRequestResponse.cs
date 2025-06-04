using Marketplace.Domain.Entities;

namespace Marketplace.Application.Responses;

public class SellerRequestResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public UserDto? User { get; set; }
    public CompanyRequestDataDto CompanyRequestData { get; set; }
    public FinanceRequestDataDto FinanceRequestData { get; set; }
    public ScheduleRequestDataDto ScheduleRequestData { get; set; }
    public string AdditionalInformation { get; set; }
    public RequestStatus Status { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public Guid? ApprovedByUser { get; set; }
    public DateTime? RejectedAt { get; set; }
    public Guid? RejectedByUser { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }

    public SellerRequestResponse() { }
}
