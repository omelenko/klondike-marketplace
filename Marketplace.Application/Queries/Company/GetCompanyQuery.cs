using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Company;

public record GetCompanyQuery(Guid Id) : IRequest<CompanyResponse>;
