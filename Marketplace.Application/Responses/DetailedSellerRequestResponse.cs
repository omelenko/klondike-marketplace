using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Responses;

public class DetailedSellerRequestResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public UserDto User { get; set; }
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
}


public class CompanyRequestDataDto
{
    public string Name { get; set; }
    public string Slug { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public string ContactEmail { get; set; }
    public string ContactPhone { get; set; }
    public string AddressRegion { get; set; }
    public string AddressCity { get; set; }
    public string AddressStreet { get; set; }
    public string AddressPostalCode { get; set; }
    public string MetaTitle { get; set; }
    public string MetaDescription { get; set; }
    public string MetaImageUrl { get; set; }
}

public class FinanceRequestDataDto
{
    public string BankAccount { get; set; }
    public string BankName { get; set; }
    public string BankCode { get; set; }
    public string TaxId { get; set; }
    public string PaymentDetails { get; set; }
}

public class ScheduleRequestDataDto
{
    public List<DayScheduleDataDto> DaySchedules { get; set; }
}

public class DayScheduleDataDto
{
    public string Day { get; set; }
    public TimeSpan OpenTime { get; set; }
    public TimeSpan CloseTime { get; set; }
    public bool IsClosed { get; set; }
}
