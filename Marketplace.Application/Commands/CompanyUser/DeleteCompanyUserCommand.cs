using MediatR;

namespace Marketplace.Application.Commands.CompanyUser;

public record DeleteCompanyUserCommand(Guid Id) : IRequest<bool>;
