using MediatR;

namespace Marketplace.Application.Commands.Company;

public record DeleteCompanyCommand(Guid Id) : IRequest<bool>;
