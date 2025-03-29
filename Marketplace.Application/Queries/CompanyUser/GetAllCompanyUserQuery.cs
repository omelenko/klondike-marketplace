using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.CompanyUser;

public record GetAllCompanyUserQuery() : IRequest<List<CompanyUserResponse>>;
