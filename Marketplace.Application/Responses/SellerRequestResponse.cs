using Marketplace.Domain.Entities;

namespace Marketplace.Application.Responses;

public class SellerRequestResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public UserDto? User { get; set; }
    public Guid CompanyId { get; set; }
    public CompanyDto? Company { get; set; }
    public string AdditionalInformation { get; set; }
    public RequestStatus Status { get; set; }
    public DateTime ApprovedAt { get; set; }
    public Guid ApprovedByUser { get; set; }
    public DateTime RejectedAt { get; set; }
    public Guid RejectedByUser { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }

    public SellerRequestResponse() { }
    public SellerRequestResponse(
        Guid id,
        Guid userId,
        Guid companyId,
        string additionalInformation,
        RequestStatus status,
        DateTime approvedAt,
        Guid approvedByUser,
        DateTime rejectedAt,
        Guid rejectedByUser,
        string? rejectionReason,
        DateTime createdAt
        )
    {
        Id = id;
        UserId = userId;
        CompanyId = companyId;
        AdditionalInformation = additionalInformation;
        Status = status;
        ApprovedAt = approvedAt;
        ApprovedByUser = approvedByUser;
        RejectedAt = rejectedAt;
        RejectedByUser = rejectedByUser;
        RejectionReason = rejectionReason;
        CreatedAt = createdAt;
    }
}
