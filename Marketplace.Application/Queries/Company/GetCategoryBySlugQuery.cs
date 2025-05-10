using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Company;

public record GetCompanyBySlugQuery(string Slug) : IRequest<CompanyResponse>;
