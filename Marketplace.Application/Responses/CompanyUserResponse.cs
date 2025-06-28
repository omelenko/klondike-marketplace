namespace Marketplace.Application.Responses;

public class CompanyUserResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid UserId { get; set; }
    public bool IsOwner { get; set; }
    public DateTime CreatedAt { get; set; }

    // User information
    public UserResponse? User { get; set; }

    public CompanyUserResponse() { }

    public CompanyUserResponse(Guid id, Guid companyId, Guid userId, bool isOwner, DateTime createdAt)
    {
        Id = id;
        CompanyId = companyId;
        UserId = userId;
        IsOwner = isOwner;
        CreatedAt = createdAt;
    }
}
