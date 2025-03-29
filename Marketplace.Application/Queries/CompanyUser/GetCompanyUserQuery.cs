using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.CompanyUser;

public record GetCompanyUserQuery(Guid Id) : IRequest<CompanyUserResponse>;
