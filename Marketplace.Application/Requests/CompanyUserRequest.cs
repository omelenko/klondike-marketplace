namespace Marketplace.Application.Requests;

public record StoreCompanyUserRequest(
    Guid CompanyId,
    Guid UserId,
    bool IsOwner
);

public record UpdateCompanyUserRequest(
    Guid? CompanyId,
    Guid? UserId,
    bool? IsOwner
);
