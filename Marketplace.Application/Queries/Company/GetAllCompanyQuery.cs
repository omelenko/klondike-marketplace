using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Company;

public record GetAllCompanyQuery() : IRequest<List<CompanyResponse>>;
