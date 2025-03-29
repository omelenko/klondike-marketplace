namespace Marketplace.Application.Responses;

public record CompanyUserResponse(
    Guid Id,
    Guid CompanyId,
    Guid UserId,
    bool IsOwner
);
