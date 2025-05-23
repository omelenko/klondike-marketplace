using Marketplace.Domain.Entities;

namespace Marketplace.Application.Responses;

public class DetailedSellerRequestResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public UserDto User { get; set; }
    public Guid CompanyId { get; set; }
    public CompanyDto Company { get; set; }
    public string AdditionalInformation { get; set; }
    public RequestStatus Status { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public Guid? ApprovedByUser { get; set; }
    public DateTime? RejectedAt { get; set; }
    public Guid? RejectedByUser { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }
}


public class CompanyDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public string ContactEmail { get; set; }
    public string ContactPhone { get; set; }
    public string AddressRegion { get; set; }
    public string AddressStreet { get; set; }
    public string AddressCity { get; set; }
    public string AddressPostalCode { get; set; }
    public bool IsApproved { get; set; }
    public bool IsFeatured { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public Guid? ApprovedByUserId { get; set; }
}
