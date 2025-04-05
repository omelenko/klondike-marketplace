namespace Marketplace.Application.Responses;

public class CompanyUserResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid UserId { get; set; }
    public bool IsOwner { get; set; }

    public CompanyUserResponse() { }
    public CompanyUserResponse(Guid id, Guid companyId, Guid userId, bool isOwner)
    {
        Id = id;
        CompanyId = companyId;
        UserId = userId;
        IsOwner = isOwner;
    }
}
