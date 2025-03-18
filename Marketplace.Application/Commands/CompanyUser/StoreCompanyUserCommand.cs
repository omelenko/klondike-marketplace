namespace Marketplace.Application.Commands.CompanyUser;

public record StoreCompanyUserCommand(
    Guid CompanyId,
    Guid UserId,
    bool IsOwner
);
