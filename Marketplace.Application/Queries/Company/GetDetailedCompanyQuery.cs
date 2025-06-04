using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Company;

public record GetDetailedCompanyQuery(Guid Id) : IRequest<DetailedCompanyResponse>;
