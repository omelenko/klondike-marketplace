using MediatR;

namespace Marketplace.Application.Commands.CompanyUser;

public record UpdateCompanyUserCommand(
    Guid Id,
    Guid? CompanyId,
    Guid? UserId,
    bool? IsOwner
) : IRequest<Unit>;
