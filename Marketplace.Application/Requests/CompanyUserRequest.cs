namespace Marketplace.Application.Requests;

public record StoreCompanyUserRequest(
    Guid CompanyId,
    Guid UserId,
    bool IsOwner
);

public record UpdateCompanyUserRequest(
    Guid Id,
    Guid? CompanyId,
    Guid? UserId,
    bool? IsOwner
);
